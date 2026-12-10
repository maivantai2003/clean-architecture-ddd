using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserDevice.Domain.Entities;

namespace UserDevice.Infrastructure.Persistence.Configurations
{
    public class DeviceOtpConfiguration : IEntityTypeConfiguration<DeviceOtp>
    {
        public void Configure(EntityTypeBuilder<DeviceOtp> builder)
        {
            builder.ToTable("device_otps");

            // Primary Key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnType("uuid")
                .ValueGeneratedNever();

            // Properties
            builder.Property(x => x.UserDeviceId)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Property(x => x.OtpHash)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnType("varchar(256)");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType("timestamptz");

            builder.Property(x => x.ExpiredAt)
                .IsRequired()
                .HasColumnType("timestamptz");

            builder.Property(x => x.VerifiedAt)
                .IsRequired(false)
                .HasColumnType("timestamptz");

            builder.Property(x => x.IsUsed)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.FailedAttempts)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(x => x.IsLocked)
                .IsRequired()
                .HasDefaultValue(false);

            // Indexes
            builder.HasIndex(x => x.UserDeviceId)
                .HasDatabaseName("ix_device_otps_user_device_id");

            builder.HasIndex(x => new
            {
                x.UserDeviceId,
                x.IsUsed,
                x.ExpiredAt
            })
            .HasDatabaseName("ix_device_otps_device_used_expired");

            // Relationship
            builder.HasOne<UserDevice.Domain.Entities.UserDevice>()
                .WithMany()
                .HasForeignKey(x => x.UserDeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
