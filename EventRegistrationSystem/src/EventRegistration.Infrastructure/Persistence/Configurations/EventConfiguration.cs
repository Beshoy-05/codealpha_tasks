using EventRegistration.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventRegistration.Infrastructure.Persistence.Configurations;

public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_Events_EndDate_After_StartDate",
                "EndDate > StartDate");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(Event.TitleMaxLength);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(Event.DescriptionMaxLength);

        builder.Property(e => e.Location)
            .IsRequired()
            .HasMaxLength(Event.LocationMaxLength);

        builder.Property(e => e.StartDate)
            .IsRequired();

        builder.Property(e => e.EndDate)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.HasIndex(e => e.StartDate)
            .HasDatabaseName("IX_Events_StartDate");

        builder.Navigation(e => e.Registrations)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
