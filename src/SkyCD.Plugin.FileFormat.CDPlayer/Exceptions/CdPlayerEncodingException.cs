using System;
using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.CDPlayer.Exceptions;

/// <summary>
/// Exception thrown when decoding a CDPlayer.ini file encounters invalid or malformed character sequences.
/// </summary>
public sealed class CdPlayerEncodingException : Exception, IExceptionTranslationArguments
{
    private const string DefaultMessage = "Failed to decode CDPlayer.ini text using encoding '{0}': {1}.";

    public CdPlayerEncodingException(string encodingName, string details)
        : base(string.Format(DefaultMessage, encodingName, details))
    {
        TranslationArguments = [encodingName];
    }

    public CdPlayerEncodingException(string encodingName, string details, Exception innerException)
        : base(string.Format(DefaultMessage, encodingName, details), innerException)
    {
        TranslationArguments = [encodingName];
    }

    public IReadOnlyList<object> TranslationArguments { get; }
}
