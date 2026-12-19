using SkyCD.Testing;
using System;
using SkyCD.SDK.Models;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.FileFormat.CDPlayer.Exceptions;
using SkyCD.Plugin.FileFormat.CDPlayer.Models;
using SkyCD.Plugin.FileFormat.CDPlayer.Parsing;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.FileFormat.CDPlayer.Tests;

public sealed class CdPlayerReaderTests
{
    [Fact]
    public async Task CurrentReaderContractPreservesDiscHierarchyAndSummary()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "CdPlayerIni", "cdplayer-standard.ini");
        var plugin = new CdPlayerIniPlugin();
        using var stream = File.OpenRead(path);
        Assert.True(plugin.CanHandleContent(stream));
        Assert.Equal(0, stream.Position);

        using var contents = new InMemoryCatalogRepository();
        await Assert.IsAssignableFrom<IFileReader>(plugin).ReadAsync(path, contents);
        var records = await contents.Items.GetAll().ToArrayAsync();
        var discs = records.Where(record => record.Kind == CatalogItemKind.Media).ToArray();
        Assert.NotEmpty(discs);
        Assert.All(records.Where(record => record.Kind == CatalogItemKind.File), track =>
            Assert.Contains(discs, disc => disc.Id == track.ParentId));
        Assert.IsType<CdPlayerIniImportSummary>(contents.Properties["importSummary"]);
    }

    [Fact]
    public async Task ReaderReportsOriginalSizeLimitAndLocalizedArguments()
    {
        var path = Path.GetTempFileName();
        try
        {
            await using (var stream = File.OpenWrite(path))
            {
                stream.SetLength(CdPlayerIniParser.DefaultMaxFileSizeBytes + 1);
            }

            var failure = await Assert.ThrowsAsync<CdPlayerFileSizeLimitExceededException>(async () =>
                await new CdPlayerIniPlugin().ReadAsync(path, new InMemoryCatalogRepository()));
            var detail = Assert.IsAssignableFrom<IExceptionTranslationArguments>(failure);
            Assert.Equal(CdPlayerIniParser.DefaultMaxFileSizeBytes, Assert.Single(detail.TranslationArguments));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task ReaderChecksCancellationBeforeOpeningTheFile()
    {
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            await new CdPlayerIniPlugin().ReadAsync("absent.ini", new InMemoryCatalogRepository(), new CancellationToken(canceled: true)));
    }
}
