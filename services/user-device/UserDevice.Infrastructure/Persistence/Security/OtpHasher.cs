using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using UserDevice.Application.Abstractions.Security;

namespace UserDevice.Infrastructure.Persistence.Security
{
    public sealed class OtpHasher : IOtpHasher
    {
        private readonly byte[] _secretKey;

        public OtpHasher(IOptions<OtpHashOptions> options)
        {
            var encodedKey = options.Value.SecretKey;
            if (string.IsNullOrWhiteSpace(encodedKey))
                throw new InvalidOperationException(
                    "The OTP hash key must be configured in the OtpHash:SecretKey setting.");

            try
            {
                _secretKey = Convert.FromBase64String(encodedKey);
            }
            catch (FormatException exception)
            {
                throw new InvalidOperationException(
                    "The OTP hash key must be a valid Base64 value.", exception);
            }

            if (_secretKey.Length < 32)
                throw new InvalidOperationException(
                    "The OTP hash key must contain at least 32 bytes.");
        }

        public string Hash(string otp)
        {
            if (string.IsNullOrWhiteSpace(otp))
                throw new ArgumentException("OTP is required.");

            using var hmac = new HMACSHA256(_secretKey);

            var hash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(otp));

            return Convert.ToHexString(hash);
        }

        public bool Verify(string otp, string hash)
        {
            if (string.IsNullOrWhiteSpace(otp) ||
                string.IsNullOrWhiteSpace(hash))
                return false;

            try
            {
                var expectedHash = Convert.FromHexString(hash);

                using var hmac = new HMACSHA256(_secretKey);

                var actualHash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(otp));

                return CryptographicOperations.FixedTimeEquals(
                    actualHash,
                    expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
