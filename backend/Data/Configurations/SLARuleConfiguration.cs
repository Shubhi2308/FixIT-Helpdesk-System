using FixIt.Api.Entities;
using FixIt.Api.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FixIt.Api.Data.Configurations;

public class SLARuleConfiguration : IEntityTypeConfiguration<SLARule>
{
    public void Configure(EntityTypeBuilder<SLARule> builder)
    {
        builder.HasKey(s => s.RuleId);

        builder.Property(s => s.Priority)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(s => s.Priority)
            .IsUnique();

        builder.HasData(
            new SLARule { RuleId = 1, Priority = TicketPriority.Low, HoursToResolve = 72, Description = "Low priority - 72 hours" },
            new SLARule { RuleId = 2, Priority = TicketPriority.Medium, HoursToResolve = 48, Description = "Medium priority - 48 hours" },
            new SLARule { RuleId = 3, Priority = TicketPriority.High, HoursToResolve = 24, Description = "High priority - 24 hours" },
            new SLARule { RuleId = 4, Priority = TicketPriority.Critical, HoursToResolve = 4, Description = "Critical priority - 4 hours" }
        );
    }
}
