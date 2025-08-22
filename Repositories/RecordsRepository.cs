using Dapper;
using WebhookPublisherService.Data;
using WebhookPublisherService.Models;
 

namespace WebhookPublisherService.Repositories;

public class RecordsRepository : IRecordsRepository
{
	private readonly IDataContext _dataContext;

	public RecordsRepository(IDataContext dataContext)
	{
		_dataContext = dataContext;
	}

	public async Task<IReadOnlyList<InputRecord>> GetPendingInputsAsync(CancellationToken cancellationToken)
	{
		var sql = $@"
			SELECT i.Id, i.AppId, i.ApplicantName, i.ApplicantEmail, i.DateAdded, i.Status
			FROM webhookpublishinput i
			WHERE i.Status = 'Pending'
			ORDER BY i.Id ASC";

		using var connection = _dataContext.CreateConnection();
		var results = await connection.QueryAsync<InputRecord>(new CommandDefinition(sql, cancellationToken: cancellationToken));
		return results.ToList();
	}

	public async Task InsertOutputAsync(OutputRecord outputRecord, CancellationToken cancellationToken)
	{
		var sql = $@"
			INSERT INTO webhookpublishoutput (InputId, AppId, ResponseMessage, Status)
			VALUES (@InputId, @AppId, @ResponseMessage, @Status);";

		using var connection = _dataContext.CreateConnection();
		await connection.ExecuteAsync(new CommandDefinition(sql, outputRecord, cancellationToken: cancellationToken));
	}

	public async Task<int> UpdateInputStatusAsync(int inputId, string status, CancellationToken cancellationToken)
	{
		var sql = $@"UPDATE webhookpublishinput SET Status = @Status WHERE Id = @Id";
		using var connection = _dataContext.CreateConnection();
		return await connection.ExecuteAsync(new CommandDefinition(sql, new { Id = inputId, Status = status }, cancellationToken: cancellationToken));
	}
}


