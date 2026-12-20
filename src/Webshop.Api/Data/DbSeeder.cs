using Microsoft.EntityFrameworkCore;

using Webshop.Api.Entities;

namespace Webshop.Api.Data;

public static class DbSeeder
{
	public static async Task SeedAsync(AppDbContext db)
	{
		if (await db.Categories.AnyAsync())
		{
			return;
		}

		Category electronics = new() { Name = "Electronics", Slug = "electronics" };
		Category books = new() { Name = "Books", Slug = "books" };
		Category clothing = new() { Name = "Clothing", Slug = "clothing" };

		db.Categories.AddRange(electronics, books, clothing);

		db.Products.AddRange(
			new Product
			{
				Name = "Wireless Headphones",
				Description = "Over-ear, noise cancelling, 30h battery.",
				Price = 129.99m,
				StockQuantity = 25,
				Category = electronics
			},
			new Product
			{
				Name = "Mechanical Keyboard",
				Description = "Hot-swappable, tactile switches.",
				Price = 89.50m,
				StockQuantity = 40,
				Category = electronics
			},
			new Product
			{
				Name = "USB-C Hub",
				Description = "7-in-1 hub with HDMI and card reader.",
				Price = 39.95m,
				StockQuantity = 60,
				Category = electronics
			},
			new Product
			{
				Name = "Clean Architecture",
				Description = "A craftsman's guide to software structure.",
				Price = 34.00m,
				StockQuantity = 15,
				Category = books
			},
			new Product
			{
				Name = "The Pragmatic Programmer",
				Description = "Your journey to mastery.",
				Price = 42.00m,
				StockQuantity = 20,
				Category = books
			},
			new Product
			{
				Name = "Cotton T-Shirt",
				Description = "100% organic cotton, regular fit.",
				Price = 19.99m,
				StockQuantity = 100,
				Category = clothing
			},
			new Product
			{
				Name = "Hoodie",
				Description = "Heavyweight fleece, unisex.",
				Price = 54.00m,
				StockQuantity = 30,
				Category = clothing
			},
			new Product
			{
				Name = "Limited Edition Mug",
				Description = "Only 3 in stock, for testing stock limits.",
				Price = 14.50m,
				StockQuantity = 3,
				Category = clothing
			}
		);

		await db.SaveChangesAsync();
	}
}