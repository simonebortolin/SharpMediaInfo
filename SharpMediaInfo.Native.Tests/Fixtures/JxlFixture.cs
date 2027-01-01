namespace SharpMediaInfo.Native.Tests.Fixtures;

/// <summary>
/// A minimal JPEG XL container whose Exif metadata is in a Brotli-compressed ("brob") box:
/// MediaInfoLib can only read the description if it was built with Brotli.
/// </summary>
internal static class JxlFixture
{
    public const string Description = "Brotli Exif";

    public static byte[] CreateWithBrotliExif() => Convert.FromBase64String(
        "AAAADEpYTCANCocKAAAAFGZ0eXBqeGwgAAAAAGp4bCAAAAA4YnJvYkV4aWYbKQD4B4FtTpNBpJvMligYTEUQhMN5" +
        "eAlEUSDQsFaXEJQQZVQc7/Pd0+Z/NgAAAChqeGxj/woAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=");
}
