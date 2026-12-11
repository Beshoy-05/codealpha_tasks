using EventRegistration.Domain.Entities;
using EventRegistration.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventRegistration.Infrastructure.Persistence.Configurations;

public sealed class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
{
    public void Configure(EntityTypeBuilder<Registration> builder)
    {
        builder.ToTable("Registrations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(r => r.EventId)
            .IsRequired();

        builder.Property(r => r.RegistrationDate)
            .IsRequired();

        builder.HasIndex(r => new { r.UserId, r.EventId })
            .IsUnique()
            .HasDatabaseName("UX_Registrations_UserId_EventId");

        builder.HasIndex(r => r.EventId)
            .HasDatabaseName("IX_Registrations_EventId");

        builder.HasOne(r => r.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany(u => u.Registrations)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
