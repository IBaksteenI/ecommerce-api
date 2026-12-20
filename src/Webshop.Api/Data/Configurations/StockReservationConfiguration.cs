namespace Webshop.Api.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Entities;

public class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
{
	public void Configure(EntityTypeBuilder<StockReservation> builder)
	{
		builder.HasKey(r => r.Id);
		builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

		builder.HasIndex(r => new { r.Status, r.ExpiresAt });

		builder.HasOne(r => r.Order)
			.WithMany()
			.HasForeignKey(r => r.OrderId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(r => r.Product)
			.WithMany()
			.HasForeignKey(r => r.ProductId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}