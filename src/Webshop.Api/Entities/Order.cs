namespace Webshop.Api.Entities;

public class Order
{
	public int Id { get; set; }
	public int UserId { get; set; }
	public User User { get; set; } = null!;
	public OrderStatus Status { get; set; } = OrderStatus.Pending;
	public decimal TotalAmount { get; set; }
	public string? StripeSessionId { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public List<OrderItem> Items { get; set; } = [];
}