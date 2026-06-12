using FluentAssertions;
using NfseNacional.Clients;
using Xunit;

namespace NfseNacional.UnitTests;

public class MascararUrlTests
{
    [Fact]
    public void MascararUrl_OcultaChaveDeAcesso()
    {
        var chave = new string('1', 50);
        var url = $"https://sefin.producaorestrita.nfse.gov.br/SefinNacional/nfse/{chave}";

        var mascarada = NfseNacionalHttpClient.MascararUrl(url);

        mascarada.Should().NotContain(chave);
        mascarada.Should().Be("/SefinNacional/nfse/11111111***");
    }

    [Fact]
    public void MascararUrl_OcultaIdDps()
    {
        var idDps = "DPS3106200211444777000161009000000000000000042";
        var url = $"https://sefin.producaorestrita.nfse.gov.br/SefinNacional/dps/{idDps}";

        var mascarada = NfseNacionalHttpClient.MascararUrl(url);

        mascarada.Should().NotContain(idDps);
        mascarada.Should().StartWith("/SefinNacional/dps/DPS31062***");
    }

    [Fact]
    public void MascararUrl_NaoAlteraPathsCurtos()
    {
        var mascarada = NfseNacionalHttpClient.MascararUrl("https://sefin.producaorestrita.nfse.gov.br/SefinNacional/nfse");

        mascarada.Should().Be("/SefinNacional/nfse");
    }
}
