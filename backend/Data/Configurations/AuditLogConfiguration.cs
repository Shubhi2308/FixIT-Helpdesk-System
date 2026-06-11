using FixIt.Api.Entities;
using FixIt.Api.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FixIt.Api.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.LogId);

        builder.Property(a => a.OldStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.NewStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.Action)
            .HasMaxLength(100);

        builder.Property(a => a.Details)
            .HasMaxLength(1000);

        builder.HasIndex(a => a.ChangedAt);
        builder.HasIndex(a => a.TicketId);

        builder.HasOne(a => a.Ticket)
            .WithMany(t => t.AuditLogs)
            .HasForeignKey(a => a.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.ChangedByUser)
            .WithMany()
            .HasForeignKey(a => a.ChangedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
