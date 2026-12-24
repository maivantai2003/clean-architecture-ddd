using Microsoft.Extensions.Options;
using UserDevice.Infrastructure.Persistence.Security;

namespace UserDevice.Tests;

public sealed class OtpHasherTests
{
    [Fact]
    public void HashCanBeVerifiedAndDoesNotMatchDifferentOtp()
    {
        var hasher = new OtpHasher(Options.Create(new OtpHashOptions
        {
            SecretKey = Convert.ToBase64String(new byte[32])
        }));
        var hash = hasher.Hash("012345");

        Assert.True(hasher.Verify("012345", hash));
        Assert.False(hasher.Verify("654321", hash));
    }

    [Fact]
    public void RejectsKeysShorterThan256Bits()
    {
        var options = Options.Create(new OtpHashOptions
        {
            SecretKey = Convert.ToBase64String(new byte[31])
        });

        Assert.Throws<InvalidOperationException>(() => new OtpHasher(options));
    }
}
