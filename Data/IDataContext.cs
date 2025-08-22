using System.Data;

namespace WebhookPublisherService.Data;

public interface IDataContext
{
	IDbConnection CreateConnection();
}


