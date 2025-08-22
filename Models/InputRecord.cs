namespace WebhookPublisherService.Models;

public class InputRecord
{
	public int Id { get; set; }
	public string AppId { get; set; } = string.Empty;
	public string? ApplicantName { get; set; }
	public string? ApplicantEmail { get; set; }
	public DateTime DateAdded { get; set; }
    public string Status { get; set; } = "Pending";
}


