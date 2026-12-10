namespace UserDevice.Infrastructure.Persistence.Security
{
    public sealed class OtpHashOptions
    {
        public const string SectionName = "OtpHash";

        public string SecretKey { get; set; } = null!;
    }
}
