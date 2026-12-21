using SkyCD.SDK.Localization;
using System;
using SkyCD.SDK.Plugins;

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
