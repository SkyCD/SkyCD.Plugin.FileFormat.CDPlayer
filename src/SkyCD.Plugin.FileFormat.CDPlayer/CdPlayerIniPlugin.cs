using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.Plugin.FileFormat.CDPlayer.Parsing;

namespace SkyCD.Plugin.FileFormat.CDPlayer;

/// <summary>Reads classic Windows CD Player databases as catalog records.</summary>
public sealed class CdPlayerIniPlugin : IFileReader, IContentAwareFileFormatCapability
{
    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "cdplayer-ini",
            DisplayName: "Windows CD Player Database",
            Extensions: [".ini"],
            MimeTypes: ["text/plain", "application/x-ini"],
            CanRead: true,
            CanWrite: false);

    public bool CanHandleContent(Stream stream, string? fileName = null) =>
        stream.CanSeek && CdPlayerIniParser.CanHandle(stream);

    public FileReadResult ReadAsync(string sourcePath, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        return new FileReadResult(ReadRecordsAsync(sourcePath, metadata, cancellationToken), metadata.AsReadOnly());
    }

    private static async IAsyncEnumerable<CatalogRecord> ReadRecordsAsync(string path,
        Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var source = File.OpenRead(path);
        var document = await Task.Run(() => CdPlayerIniParser.Parse(source, cancellationToken: cancellationToken),
            cancellationToken).ConfigureAwait(false);
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new CatalogRecord((string)row["nodeId"]!, (string)row["name"]!,
                (string)row["kind"]! == "media" ? CatalogRecordKind.Media : CatalogRecordKind.File)
            {
                ParentId = (string?)row["parentId"],
                Size = 0,
                Properties = new SkyCD.SDK.Properties.PropertiesCollection((Dictionary<string, object?>)row["properties"]!)
            };
        }

        metadata["importSummary"] = document.Summary;
    }
}
