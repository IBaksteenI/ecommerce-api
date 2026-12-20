namespace Webshop.Api.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Entities;

public class ProcessedWebhookEventConfiguration : IEntityTypeConfiguration<ProcessedWebhookEvent>
{
	public void Configure(EntityTypeBuilder<ProcessedWebhookEvent> builder)
	{
		builder.HasKey(e => e.Id);
		builder.Property(e => e.Id).HasMaxLength(255).ValueGeneratedNever();
	}
}