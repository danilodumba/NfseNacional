using FluentAssertions;
using NfseNacional.Xml;
using Xunit;

namespace NfseNacional.UnitTests;

public class GzipBase64Tests
{
    [Fact]
    public void Compress_Decompress_RoundTrip()
    {
        const string original = "<DPS versao=\"1.00\"><infDPS Id=\"DPS123\">conteúdo ção</infDPS></DPS>";

        var comprimido = GzipBase64.Compress(original);
        var resultado = GzipBase64.Decompress(comprimido);

        comprimido.Should().NotBeNullOrEmpty();
        resultado.Should().Be(original);
    }
}
