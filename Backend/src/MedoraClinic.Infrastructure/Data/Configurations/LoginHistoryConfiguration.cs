using MedoraClinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedoraClinic.Infrastructure.Data.Configurations;

public class LoginHistoryConfiguration : IEntityTypeConfiguration<LoginHistory>
{
    public void Configure(EntityTypeBuilder<LoginHistory> builder)
    {
        builder.HasKey(history => history.Id);

        builder.Property(history => history.IpAddress)
            .IsRequired()
            .HasMaxLength(45); // IPv6 max length

        builder.Property(history => history.UserAgent)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(history => history.LoggedInAt)
            .IsRequired();

        builder.Property(history => history.Succeeded)
            .IsRequired();

        builder.HasIndex(history => history.UserId);
        builder.HasIndex(history => history.LoggedInAt);

        builder.HasOne(history => history.User)
            .WithMany()
            .HasForeignKey(history => history.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
