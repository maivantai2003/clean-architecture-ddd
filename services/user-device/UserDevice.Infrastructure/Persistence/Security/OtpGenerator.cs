
using System.Security.Cryptography;
using UserDevice.Application.Abstractions.Security;

namespace UserDevice.Infrastructure.Persistence.Security
{
    public sealed class OtpGenerator : IOtpGenerator
    {
        private const int OtpLength = 6;
        private const int OtpMaxValue = 1_000_000;

        public string Generate()
        {
            var value = RandomNumberGenerator.GetInt32(OtpMaxValue);

            return value.ToString($"D{OtpLength}");
        }
    }
}
