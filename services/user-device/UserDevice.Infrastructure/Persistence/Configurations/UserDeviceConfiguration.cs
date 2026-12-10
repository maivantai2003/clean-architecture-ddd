using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace UserDevice.Infrastructure.Persistence.Configurations
{
    public class UserDeviceConfiguration : IEntityTypeConfiguration<UserDevice.Domain.Entities.UserDevice>
    {
        public void Configure(EntityTypeBuilder<UserDevice.Domain.Entities.UserDevice> builder)
        {
            builder.ToTable("user_devices");

            // Primary Key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .HasColumnType("uuid")
                .ValueGeneratedNever();

            // User Information
            builder.Property(x => x.UserId)
                .IsRequired()
                .HasColumnType("uuid");

            // Device Information
            builder.Property(x => x.DeviceId)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("varchar(200)");

            builder.Property(x => x.DeviceName)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.DeviceType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            builder.Property(x => x.OperatingSystem)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.Property(x => x.Browser)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            // Location Information
            builder.Property(x => x.Location)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnType("varchar(255)")
                .HasDefaultValue("Unknown");

            builder.Property(x => x.IpAddress)
                .HasMaxLength(45)
                .HasColumnType("varchar(45)");

            // Firebase
            builder.Property(x => x.FirebaseToken)
                .HasMaxLength(500)
                .HasColumnType("varchar(500)");

            // Device Status
            builder.Property(x => x.IsTrusted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            // Timestamps
            builder.Property(x => x.LastLoginAt)
                .IsRequired()
                .HasColumnType("timestamptz");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType("timestamptz");

            builder.Property(x => x.UpdatedAt)
                .IsRequired()
                .HasColumnType("timestamptz");

            // Indexes

            // One device per user
            builder.HasIndex(x => new
            {
                x.UserId,
                x.DeviceId
            })
            .IsUnique()
            .HasDatabaseName("ux_user_devices_user_device");

            // Find all devices of a user
            builder.HasIndex(x => x.UserId)
                .HasDatabaseName("ix_user_devices_user_id");

            // Find active devices of a user
            builder.HasIndex(x => new
            {
                x.UserId,
                x.Status
            })
            .HasDatabaseName("ix_user_devices_user_status");

        }
    }
}
