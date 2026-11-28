using System.Reflection;
using SkyCD.Testing;
using Xunit;

namespace SkyCD.Plugin.FileFormat.CDPlayer.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesPluginCapabilities()
    {
        var metadata = PluginAssemblyMetadata.Inspect(Assembly.Load("SkyCD.Plugin.FileFormat.CDPlayer"));

        Assert.NotEmpty(metadata.CapabilityTypes);
    }
}
