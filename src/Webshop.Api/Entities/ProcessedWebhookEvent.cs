namespace Webshop.Api.Entities;

public class ProcessedWebhookEvent
{
	public string Id { get; set; } = string.Empty;
	public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}