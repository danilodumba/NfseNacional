using System.Xml;
using FluentAssertions;
using NfseNacional.Configuration;
using NfseNacional.Models;
using NfseNacional.Requests;
using NfseNacional.Xml;
using Xunit;

namespace NfseNacional.UnitTests;

public class DpsXmlBuilderTests
{
    private static EmitirNfseRequest RequestValido() => new()
    {
        NumeroDps = 42,
        Prestador = new Prestador
        {
            Cnpj = "11444777000161",
            CodigoMunicipio = "3106200",
            RazaoSocial = "Empresa Teste"
        },
        Servico = new Servico
        {
            CodigoServico = "0107",
            Discriminacao = "Desenvolvimento de software",
            CodigoMunicipioPrestacao = "3106200",
            ValorServico = 1500.00m,
            AliquotaIss = 0.02m
        }
    };

    [Fact]
    public void Build_IdDps_ComposicaoCorreta()
    {
        var opts = new NfseNacionalOptions { Ambiente = AmbienteNfse.Homologacao, Serie = "00900" };

        var dps = DpsXmlBuilder.Build(RequestValido(), opts);

        // DPS + cMun(7) + tpInsc(1) + cnpj(14) + serie + nDPS(15)
        dps.IdDps.Should().Be("DPS3106200" + "2" + "11444777000161" + "00900" + "000000000000042");
        dps.IdDps.Should().StartWith("DPS");
    }

    [Fact]
    public void Build_GeraXmlValido_ComTpAmbHomologacao()
    {
        var opts = new NfseNacionalOptions { Ambiente = AmbienteNfse.Homologacao };

        var dps = DpsXmlBuilder.Build(RequestValido(), opts);

        var doc = new XmlDocument();
        var act = () => doc.LoadXml(dps.Xml);
        act.Should().NotThrow();

        var ns = new XmlNamespaceManager(doc.NameTable);
        ns.AddNamespace("n", "http://www.sped.fazenda.gov.br/nfse");
        doc.SelectSingleNode("//n:tpAmb", ns)!.InnerText.Should().Be("2");
        doc.SelectSingleNode("//n:infDPS", ns)!.Attributes!["Id"]!.Value.Should().Be(dps.IdDps);
    }

    [Fact]
    public void Build_Producao_UsaTpAmb1()
    {
        var opts = new NfseNacionalOptions { Ambiente = AmbienteNfse.Producao };

        var dps = DpsXmlBuilder.Build(RequestValido(), opts);

        dps.Xml.Should().Contain("<tpAmb>1</tpAmb>");
    }

    [Fact]
    public void Build_IssNaoRetido_EmiteTpRetIssqn1_SemPAliq()
    {
        var req = RequestValido();
        req.Servico.IssRetido = false;

        var dps = DpsXmlBuilder.Build(req, new NfseNacionalOptions());

        dps.Xml.Should().Contain("<tpRetISSQN>1</tpRetISSQN>");
        dps.Xml.Should().NotContain("<pAliq>");
    }

    [Fact]
    public void Build_IssRetido_EmiteTpRetIssqn2_ComPAliqEmFracao()
    {
        var req = RequestValido();
        req.Servico.IssRetido = true;
        req.Servico.AliquotaIss = 0.02m;

        var dps = DpsXmlBuilder.Build(req, new NfseNacionalOptions());

        dps.Xml.Should().Contain("<tpRetISSQN>2</tpRetISSQN>");
        dps.Xml.Should().Contain("<pAliq>0.02</pAliq>");
    }

    [Fact]
    public void Build_RegTrib_EmiteOpSimpNacRegApTribSnRegEspTrib()
    {
        var dps = DpsXmlBuilder.Build(RequestValido(), new NfseNacionalOptions());

        dps.Xml.Should().Contain("<regTrib><opSimpNac>1</opSimpNac><regApTribSN>1</regApTribSN><regEspTrib>0</regEspTrib></regTrib>");
    }

    [Fact]
    public void Build_OptanteSimples_EmiteOpSimpNac3()
    {
        var req = RequestValido();
        req.Prestador.OptanteSimplesNacional = true;
        req.Prestador.RegimeEspecialTributacao = 5;

        var dps = DpsXmlBuilder.Build(req, new NfseNacionalOptions());

        dps.Xml.Should().Contain("<opSimpNac>3</opSimpNac>");
        dps.Xml.Should().Contain("<regEspTrib>0</regEspTrib>");
    }

    [Fact]
    public void Build_TotTrib_EmitePTotTribSN()
    {
        var dps = DpsXmlBuilder.Build(RequestValido(), new NfseNacionalOptions { PercentualTotalTributosSN = 6.00m });

        dps.Xml.Should().Contain("<totTrib><pTotTribSN>6.00</pTotTribSN></totTrib>");
    }

    [Fact]
    public void Build_PrestadorCpf_UsaTpInsc1_EElementoCpf()
    {
        var req = RequestValido();
        req.Prestador.Cnpj = "52998224725"; // CPF válido

        var dps = DpsXmlBuilder.Build(req, new NfseNacionalOptions { Serie = "00900" });

        // DPS + cMun(7) + tpInsc=1 + doc 14 (CPF com 3 zeros à esquerda) + serie + nDPS(15)
        dps.IdDps.Should().Be("DPS3106200" + "1" + "00052998224725" + "00900" + "000000000000042");
        dps.Xml.Should().Contain("<CPF>52998224725</CPF>");
        dps.Xml.Should().NotContain("<CNPJ>");
    }
}
