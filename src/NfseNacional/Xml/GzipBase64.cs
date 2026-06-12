using System.IO.Compression;
using System.Text;

namespace NfseNacional.Xml;

/// <summary>
/// Compressão GZip + codificação Base64 dos payloads XML, conforme exigido pela
/// API nacional (campos <c>*GZipB64</c>).
/// </summary>
public static class GzipBase64
{
    /// <summary>UTF-8 → GZip → Base64.</summary>
    public static string Compress(string xml)
    {
        var bytes = Encoding.UTF8.GetBytes(xml);
        using var output = new MemoryStream();
        using (var gz = new GZipStream(output, CompressionMode.Compress))
        {
            gz.Write(bytes, 0, bytes.Length);
        }
        return Convert.ToBase64String(output.ToArray());
    }

    /// <summary>Base64 → GUnzip → UTF-8.</summary>
    public static string Decompress(string gzipBase64)
    {
        var compressed = Convert.FromBase64String(gzipBase64);
        using var input = new MemoryStream(compressed);
        using var gz = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        gz.CopyTo(output);
        return Encoding.UTF8.GetString(output.ToArray());
    }
}
