using SkyCD.SDK.Services;
using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDPlayer;

public sealed class CDPlayerTranslations : IPluginCapability
{
    public CDPlayerTranslations(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(CDPlayerTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.CDPlayer.Translations."));
    }
}
