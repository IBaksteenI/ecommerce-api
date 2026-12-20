namespace Webshop.Api.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Entities;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
	public void Configure(EntityTypeBuilder<Product> builder)
	{
		builder.HasKey(p => p.Id);
		builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
		builder.Property(p => p.Description).HasMaxLength(2000);
		builder.Property(p => p.Price).HasPrecision(18, 2);
		builder.Property(p => p.Version).IsRowVersion();

		builder.HasIndex(p => p.Name);
		builder.HasIndex(p => p.CategoryId);

		builder.ToTable(t =>
			t.HasCheckConstraint("CK_Products_Price", "\"Price\" > 0"));
		builder.ToTable(t =>
			t.HasCheckConstraint("CK_Products_Stock", "\"StockQuantity\" >= 0"));

		builder.HasOne(p => p.Category)
			.WithMany(c => c.Products)
			.HasForeignKey(p => p.CategoryId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}