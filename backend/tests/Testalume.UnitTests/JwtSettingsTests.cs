using api_rest.Modules.Identity;
using Microsoft.Extensions.Configuration;

namespace Testalume.UnitTests;

public sealed class JwtSettingsTests
{
    [Fact]
    public void Signing_keys_shorter_than_32_bytes_are_rejected()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["SecurityKey"] = new string('k', 31) })
            .Build();

        var exception = Assert.Throws<InvalidOperationException>(() => new JwtSettings(configuration));

        Assert.Equal("SecurityKey must contain at least 32 bytes.", exception.Message);
    }
}
