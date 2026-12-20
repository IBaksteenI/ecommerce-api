namespace Webshop.Api.Entities;

public class StockReservation
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public Guid ProductId { get; set; }
	public Product Product { get; set; } = null!;
	public int Quantity { get; set; }
	public DateTime ExpiresAt { get; set; }
	public ReservationStatus Status { get; set; } = ReservationStatus.Active;
	public Guid OrderId { get; set; }
	public Order Order { get; set; } = null!;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}