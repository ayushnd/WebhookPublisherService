namespace WebhookPublisherService.Models;

public class OutputRecord
{
	public int Id { get; set; }
	public int InputId { get; set; }
	public string AppId { get; set; } = string.Empty;
	public string ResponseMessage { get; set; } = string.Empty;
	public string Status { get; set; } = string.Empty; // success/failed
}


