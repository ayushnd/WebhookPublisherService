using WebhookPublisherService.Models;

namespace WebhookPublisherService.Repositories;

public interface IRecordsRepository
{
	Task<IReadOnlyList<InputRecord>> GetPendingInputsAsync(CancellationToken cancellationToken);
	Task InsertOutputAsync(OutputRecord outputRecord, CancellationToken cancellationToken);
	Task<int> UpdateInputStatusAsync(int inputId, string status, CancellationToken cancellationToken);
}


