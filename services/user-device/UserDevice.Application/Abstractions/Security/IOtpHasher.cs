namespace UserDevice.Application.Abstractions.Security
{
    public interface IOtpHasher
    {
        string Hash(string otp);
        bool Verify(string otp, string hash);
    }
}
