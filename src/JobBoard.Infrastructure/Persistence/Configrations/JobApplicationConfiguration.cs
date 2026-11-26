using JobBoard.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobBoard.Infrastructure.Persistence.Configrations
{
    public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
    {
        public void Configure(EntityTypeBuilder<JobApplication> builder)
        {
            builder.HasKey(ja => ja.Id);

            builder.Property(ja => ja.CandidateId)
                .IsRequired();

            builder.Property(ja => ja.CoverLetter)
                .HasMaxLength(3000);

            builder.Property(ja => ja.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(ja => ja.AppliedAt)
                .IsRequired();

            builder.HasIndex(ja => new { ja.CandidateId, ja.JobId })
                .IsUnique();

            builder.HasOne(ja => ja.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(ja => ja.CandidateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ja => ja.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(ja => ja.JobId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ja => ja.Resume)
                .WithMany(r => r.Applications)
                .HasForeignKey(ja => ja.ResumeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
