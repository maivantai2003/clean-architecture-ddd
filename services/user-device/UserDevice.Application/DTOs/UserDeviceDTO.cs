using UserDevice.Domain.Enums;

namespace UserDevice.Application.DTOs
{
    public record UserDeviceDto(
        Guid Id,
        Guid UserId,
        string DeviceId,
        string DeviceName,
        DeviceType DeviceType,
        string? OperatingSystem,
        string? Browser,
        string Location,
        string? IpAddress,
        bool IsTrusted,
        DeviceStatus Status,
        DateTime LastLoginAt,
        DateTime CreatedAt
    );
}
