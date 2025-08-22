using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace WebhookPublisherService.Data;

public class DataContext : IDataContext
{
	private readonly string _connectionString;

	public DataContext(IConfiguration configuration)
	{
		_connectionString = configuration.GetConnectionString("DefaultConnection")
			?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
	}

	public IDbConnection CreateConnection()
	{
		return new MySqlConnection(_connectionString);
	}
}


