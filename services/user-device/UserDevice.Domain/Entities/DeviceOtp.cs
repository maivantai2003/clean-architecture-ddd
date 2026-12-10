namespace UserDevice.Domain.Entities
{
    public class DeviceOtp
    {
        public Guid Id { get; private set; }

        public Guid UserDeviceId { get; private set; }

        public string OtpHash { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public DateTime ExpiredAt { get; private set; }

        public DateTime? VerifiedAt { get; private set; }

        public bool IsUsed { get; private set; }

        public int FailedAttempts { get; private set; }

        public bool IsLocked { get; private set; }

        private const int MaxFailedAttempts = 5;

        private DeviceOtp() { }

        public static DeviceOtp Create(
            Guid userDeviceId,
            string otpHash,
            DateTime createdAt,
            int expireMinutes = 5)
        {
            if (userDeviceId == Guid.Empty)
                throw new ArgumentException("Invalid UserDeviceId.");

            if (string.IsNullOrWhiteSpace(otpHash))
                throw new ArgumentException("OTP hash is required.");

            if (expireMinutes <= 0)
                throw new ArgumentException("Invalid expiration time.");

            return new DeviceOtp
            {
                Id = Guid.NewGuid(),
                UserDeviceId = userDeviceId,
                OtpHash = otpHash,
                CreatedAt = createdAt,
                ExpiredAt = createdAt.AddMinutes(expireMinutes),
                IsUsed = false,
                IsLocked = false,
                FailedAttempts = 0
            };
        }

        public void RegisterFailedAttempt(DateTime now)
        {
            EnsureCanVerify(now);

            FailedAttempts++;

            if (FailedAttempts >= MaxFailedAttempts)
                IsLocked = true;
        }

        public void MarkUsed(DateTime verifiedAt)
        {
            EnsureCanVerify(verifiedAt);

            IsUsed = true;
            VerifiedAt = verifiedAt;
        }

        public void EnsureCanVerify(DateTime now)
        {
            if (IsUsed)
                throw new InvalidOperationException(
                    "OTP has already been used.");

            if (IsLocked)
                throw new InvalidOperationException(
                    "OTP has been locked.");

            if (now >= ExpiredAt)
                throw new InvalidOperationException(
                    "OTP has expired.");
        }
    }
}
