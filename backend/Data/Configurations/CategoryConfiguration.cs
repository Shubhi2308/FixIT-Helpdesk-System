using FixIt.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FixIt.Api.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.CategoryId);

        builder.Property(c => c.CategoryName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(c => c.CategoryName)
            .IsUnique();

        builder.HasData(
            new Category { CategoryId = 1, CategoryName = "Hardware", Description = "Hardware related issues" },
            new Category { CategoryId = 2, CategoryName = "Software", Description = "Software and application issues" },
            new Category { CategoryId = 3, CategoryName = "Network", Description = "Network connectivity issues" },
            new Category { CategoryId = 4, CategoryName = "Email", Description = "Email and messaging issues" },
            new Category { CategoryId = 5, CategoryName = "Access Request", Description = "Access and permissions requests" },
            new Category { CategoryId = 6, CategoryName = "Security", Description = "Security related incidents" },
            new Category { CategoryId = 7, CategoryName = "Printer", Description = "Printer and peripheral issues" },
            new Category { CategoryId = 8, CategoryName = "Other", Description = "Other IT issues" }
        );
    }
}
