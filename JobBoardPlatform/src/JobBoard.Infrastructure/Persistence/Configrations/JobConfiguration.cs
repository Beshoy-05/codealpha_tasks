using JobBoard.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobBoard.Infrastructure.Persistence.Configrations
{
    public class JobConfiguration : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            builder.HasKey(j => j.Id);

            builder.Property(j => j.EmployerId)
                .IsRequired();

            builder.Property(j => j.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(j => j.Description)
                .IsRequired()
                .HasMaxLength(4000);

            builder.Property(j => j.Requirements)
                .IsRequired()
                .HasMaxLength(4000);

            builder.Property(j => j.Location)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(j => j.EmploymentType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(j => j.ExperienceLevel)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(j => j.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(j => j.CreatedAt)
                .IsRequired();

            builder.HasIndex(j => j.EmployerId);

            builder.HasIndex(j => j.Status);
        }
    }
}
