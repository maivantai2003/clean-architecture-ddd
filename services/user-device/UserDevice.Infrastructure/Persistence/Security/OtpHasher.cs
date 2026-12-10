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
            _secretKey = Convert.FromBase64String(
                options.Value.SecretKey);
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
