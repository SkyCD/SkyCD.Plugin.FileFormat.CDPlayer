using SkyCD.SDK.Attributes;
using SkyCD.SDK.Capabilities;
using Xunit;

namespace SkyCD.Plugin.FileFormat.CDPlayer.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesPluginCapabilities()
    {
        var assembly = System.Reflection.Assembly.Load("SkyCD.Plugin.FileFormat.CDPlayer");
        Assert.Contains(assembly.GetTypes(), type => !type.IsAbstract &&
            typeof(IPluginCapability).IsAssignableFrom(type));
        Assert.Contains(assembly.GetCustomAttributesData(),
            attribute => attribute.AttributeType == typeof(PluginIdAttribute));
    }
}
