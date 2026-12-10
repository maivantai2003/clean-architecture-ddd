using UserDevice.Domain.Enums;

namespace UserDevice.Domain.Entities
{
    public class UserDevice
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        public string DeviceId { get; private set; } = null!;

        public string DeviceName { get; private set; } = null!;

        public DeviceType DeviceType { get; private set; }

        public string? OperatingSystem { get; private set; }

        public string? Browser { get; private set; }

        public string Location { get; private set; } = "Unknown";

        public string? IpAddress { get; private set; }

        public string? FirebaseToken { get; private set; }

        public bool IsTrusted { get; private set; }

        public DeviceStatus Status { get; private set; }

        public DateTime LastLoginAt { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        private UserDevice() { }

        public static UserDevice Create(
            Guid userId,
            string deviceId,
            string deviceName,
            DeviceType deviceType,
            string? operatingSystem,
            string? browser,
            string? location,
            string? ipAddress,
            string? firebaseToken,
            DateTime createdAt)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required.");

            if (string.IsNullOrWhiteSpace(deviceId))
                throw new ArgumentException("DeviceId is required.");

            if (string.IsNullOrWhiteSpace(deviceName))
                throw new ArgumentException("DeviceName is required.");

            if (!Enum.IsDefined(deviceType) ||
                deviceType == DeviceType.Unknown)
                throw new ArgumentException("Invalid device type.");

            return new UserDevice
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                DeviceId = deviceId.Trim(),
                DeviceName = deviceName.Trim(),
                DeviceType = deviceType,
                OperatingSystem = operatingSystem,
                Browser = browser,
                Location = location?.Trim() ?? "Unknown",
                IpAddress = ipAddress,
                FirebaseToken = firebaseToken,
                IsTrusted = false,
                Status = DeviceStatus.PendingVerification,
                LastLoginAt = createdAt,
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            };
        }

        public void MarkTrusted(DateTime verifiedAt)
        {
            if (Status == DeviceStatus.Revoked)
                throw new InvalidOperationException(
                    "Cannot trust a revoked device.");

            IsTrusted = true;
            Status = DeviceStatus.Active;
            UpdatedAt = verifiedAt;
        }

        public void Revoke(DateTime revokedAt)
        {
            if (Status == DeviceStatus.Revoked)
                return;

            Status = DeviceStatus.Revoked;
            IsTrusted = false;
            FirebaseToken = null;
            UpdatedAt = revokedAt;
        }

        public void UpdateFirebaseToken(string? token, DateTime updatedAt)
        {
            EnsureActive();

            if (string.IsNullOrWhiteSpace(token))
                return;

            if (FirebaseToken == token)
                return;

            FirebaseToken = token;
            UpdatedAt = updatedAt;
        }

        public void UpdateLocation(
            string? location,
            string? ipAddress,
            DateTime updatedAt)
        {
            EnsureActive();

            if (!string.IsNullOrWhiteSpace(location))
                Location = location.Trim();

            if (!string.IsNullOrWhiteSpace(ipAddress))
                IpAddress = ipAddress;

            UpdatedAt = updatedAt;
        }

        public void UpdateLoginInfo(
            string? firebaseToken,
            string? location,
            string? ipAddress,
            DateTime loginAt)
        {
            EnsureActive();

            UpdateFirebaseToken(firebaseToken, loginAt);

            UpdateLocation(location, ipAddress, loginAt);

            LastLoginAt = loginAt;
            UpdatedAt = loginAt;
        }

        public void EnsureActive()
        {
            if (Status != DeviceStatus.Active)
                throw new InvalidOperationException(
                    "Device is not active.");
        }
    }
}
