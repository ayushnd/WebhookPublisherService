using System.Net.Http.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WebhookPublisherService.Models;
using WebhookPublisherService.Repositories;
using WebhookPublisherService.Settings;

namespace WebhookPublisherService.Services;

public class WebhookWorker : BackgroundService
{
	private readonly ILogger<WebhookWorker> _logger;
	private readonly IRecordsRepository _repository;
	private readonly HttpClient _httpClient;
	private readonly ApiSettings _apiSettings;
    private readonly IHostApplicationLifetime _lifetime;

	public WebhookWorker(
		ILogger<WebhookWorker> logger,
		IRecordsRepository repository,
		HttpClient httpClient,
		ApiSettings apiSettings,
		IHostApplicationLifetime lifetime)
	{
		_logger = logger;
		_repository = repository;
		_httpClient = httpClient;
		_apiSettings = apiSettings;
		_lifetime = lifetime;
	}

	protected override async Task ExecuteAsync(CancellationToken cancellationToken)
	{
		_logger.LogInformation("Webhook worker started.");

		_httpClient.BaseAddress = new Uri(_apiSettings.BaseUrl);

		try
		{
			var pending = await _repository.GetPendingInputsAsync(cancellationToken);
			_logger.LogInformation("Found {Count} pending record(s)", pending.Count);
			foreach (var input in pending)
			{
				_logger.LogInformation("Executing InputId={Id}, AppId={AppId}, Name={Name}, Email={Email}", input.Id, input.AppId, input.ApplicantName, input.ApplicantEmail);
				var payload = new
				{
					input.Id,
					input.AppId,
					input.ApplicantName,
					input.ApplicantEmail,
					input.DateAdded
				};

				HttpResponseMessage response;
				try
				{
					var endpoint = $"{_apiSettings.EndpointPath}{input.AppId}";
					response = await _httpClient.PostAsJsonAsync(endpoint, payload, cancellationToken);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "HTTP request failed for InputId {InputId}", input.Id);
					await _repository.InsertOutputAsync(new OutputRecord
					{
						InputId = input.Id,
						AppId = input.AppId,
						ResponseMessage = ex.Message,
						Status = "failed"
					}, cancellationToken);
					await _repository.UpdateInputStatusAsync(input.Id, "Failed", cancellationToken);
					_logger.LogInformation("Updated status for InputId={Id} to Failed", input.Id);
					continue;
				}

				var success = response.IsSuccessStatusCode;
				var message = success
					? (await response.Content.ReadAsStringAsync(cancellationToken))
					: $"{(int)response.StatusCode} {response.ReasonPhrase}";

				await _repository.InsertOutputAsync(new OutputRecord
				{
					InputId = input.Id,
					AppId = input.AppId,
					ResponseMessage = message,
					Status = success ? "success" : "failed"
				}, cancellationToken);
				await _repository.UpdateInputStatusAsync(input.Id, success ? "Completed" : "Failed", cancellationToken);
				_logger.LogInformation("Updated status for InputId={Id} to {Status}", input.Id, success ? "Completed" : "Failed");
			}
		}
		catch (OperationCanceledException)
		{
			// Graceful shutdown
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Worker error");
		}

		// Stop the host after one run
		_lifetime.StopApplication();
	}
}


