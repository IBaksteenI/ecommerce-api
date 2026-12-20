namespace Webshop.Api.Entities;

public class ProcessedWebhookEvent
{
	public int Id { get; set; }
	public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}