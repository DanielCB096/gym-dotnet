using GymService.Modules.Identity;
using Xunit;

namespace GymService.Tests;

public class TotpSecretCodecTests
{
    [Fact]
    public void Generate_Returns_32_Char_Base32()
    {
        var secret = TotpSecretCodec.Generate();

        Assert.Equal(32, secret.Length);
        Assert.All(secret, c => Assert.Contains(c, "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567"));
        Assert.Equal(TotpSecretCodec.SecretSizeBytes, TotpSecretCodec.Decode(secret).Length);
    }

    [Fact]
    public void Decode_Accepts_Known_Base32_Vector()
    {
        // "12345678901234567890" en Base32 (RFC 4648).
        var key = TotpSecretCodec.Decode("GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ");

        Assert.Equal("12345678901234567890", System.Text.Encoding.ASCII.GetString(key));
    }

    [Fact]
    public void ComputeCode_Matches_Rfc6238_Sha1_Vector()
    {
        var key = TotpSecretCodec.Decode("GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ");

        // RFC 6238, T=59 s, SHA-1, 8 dígitos = 94287082; 6 dígitos = 287082.
        Assert.Equal("287082", TotpSecretCodec.ComputeCode(key, 59 / 30));
    }

    [Fact]
    public void Decode_Keeps_Legacy_Base64Url_Compatibility()
    {
        // 20 bytes en cero, Base64 URL-safe sin relleno.
        var key = TotpSecretCodec.Decode("AAAAAAAAAAAAAAAAAAAAAAAAAAA");

        Assert.Equal(TotpSecretCodec.SecretSizeBytes, key.Length);
        Assert.All(key, b => Assert.Equal(0, b));
    }
}
