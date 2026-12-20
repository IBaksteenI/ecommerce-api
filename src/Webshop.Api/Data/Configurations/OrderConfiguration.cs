namespace Webshop.Api.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Entities;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
	public void Configure(EntityTypeBuilder<Order> builder)
	{
		builder.HasKey(o => o.Id);
		builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
		builder.Property(o => o.TotalAmount).HasPrecision(18, 2);
		builder.Property(o => o.StripeSessionId).HasMaxLength(255);

		// unique index on StripeSessionId that only have a sessionId
		builder.HasIndex(o => o.StripeSessionId)
			.IsUnique()
			.HasFilter("\"StripeSessionId\" IS NOT NULL");

		builder.HasIndex(o => o.UserId);

		builder.HasOne(o => o.User)
			.WithMany(u => u.Orders)
			.HasForeignKey(o => o.UserId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}