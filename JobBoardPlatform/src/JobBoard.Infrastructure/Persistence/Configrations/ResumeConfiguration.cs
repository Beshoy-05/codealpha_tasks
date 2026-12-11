using JobBoard.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobBoard.Infrastructure.Persistence.Configrations
{
    public class ResumeConfiguration : IEntityTypeConfiguration<Resume>
    {
        public void Configure(EntityTypeBuilder<Resume> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.CandidateId)
                .IsRequired();

            builder.Property(r => r.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(r => r.FileUrl)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(r => r.UploadedAt)
                .IsRequired();

            builder.HasIndex(r => r.CandidateId);
        }
    }
}
