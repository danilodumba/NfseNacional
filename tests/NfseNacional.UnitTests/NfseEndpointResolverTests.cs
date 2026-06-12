using FluentAssertions;
using NfseNacional.Configuration;
using Xunit;

namespace NfseNacional.UnitTests;

public class NfseEndpointResolverTests
{
    [Fact]
    public void Homologacao_UsaUrlPadrao()
    {
        var r = new NfseEndpointResolver(AmbienteNfse.Homologacao);
        r.BaseUrl.Should().Be("https://sefin.producaorestrita.nfse.gov.br");
        r.Emissao().Should().Be("https://sefin.producaorestrita.nfse.gov.br/SefinNacional/nfse");
        r.ConsultaNfse("ABC").Should().EndWith("/SefinNacional/nfse/ABC");
        r.Eventos("ABC").Should().EndWith("/SefinNacional/nfse/ABC/eventos");
    }

    [Fact]
    public void Producao_UsaUrlPadrao()
    {
        var r = new NfseEndpointResolver(AmbienteNfse.Producao);
        r.BaseUrl.Should().Be("https://sefin.nfse.gov.br");
    }

    [Fact]
    public void Override_SobrescreveUrl()
    {
        var r = new NfseEndpointResolver(AmbienteNfse.Homologacao, urlHomologacao: "http://localhost:9000/");
        r.BaseUrl.Should().Be("http://localhost:9000");
        r.Emissao().Should().Be("http://localhost:9000/SefinNacional/nfse");
    }
}
