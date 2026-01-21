using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Osp.Models.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder.Property(r => r.ProductId)
                .IsRequired();

            builder.Property(r => r.CustomerId)
                .IsRequired();

            builder.Property(r => r.Rating)
                .IsRequired()
                .HasDefaultValue(5);

            builder.Property(r => r.Comment)
                .HasMaxLength(1000);

            builder.Property(r => r.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(r => r.UpdatedAt);

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Reviews_Rating",
                "[Rating] >= 1 AND [Rating] <= 5"
            ));

            builder.HasIndex(r => r.ProductId)
                .HasDatabaseName("IX_Reviews_ProductId");

            builder.HasIndex(r => r.CustomerId)
                .HasDatabaseName("IX_Reviews_CustomerId");

            builder.HasIndex(r => r.Rating)
                .HasDatabaseName("IX_Reviews_Rating");

            builder.HasIndex(r => r.CreatedAt)
                .HasDatabaseName("IX_Reviews_CreatedAt");

            builder.HasIndex(r => new { r.ProductId, r.CustomerId })
                .IsUnique()
                .HasDatabaseName("IX_Reviews_ProductId_CustomerId_Unique");

            builder.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Reviews_Products_ProductId");

            builder.HasOne(r => r.Customer)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict) 
                .HasConstraintName("FK_Reviews_Users_CustomerId");
        }
    }
}
