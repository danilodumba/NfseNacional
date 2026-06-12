using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NfseNacional.Certificates;
using NfseNacional.Clients;
using NfseNacional.Configuration;
using NfseNacional.DependencyInjection;
using NfseNacional.Models;
using NfseNacional.Requests;
using NfseNacional.Xml;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;

namespace NfseNacional.IntegrationTests;

public sealed class NfseNacionalClientTests : IDisposable
{
    private readonly WireMockServer _server;

    public NfseNacionalClientTests() => _server = WireMockServer.Start();

    private INfseNacionalClient CriarClient()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddNfseNacional(o =>
        {
            o.Ambiente = AmbienteNfse.Homologacao;
            o.CnpjPrestador = "11444777000161";
            o.CodigoMunicipio = "3106200";
            o.UrlHomologacao = _server.Url;
            o.Certificado = CertificadoDigital.FromPfx(
                UnitTests.TestCertificados.GerarPfx(), UnitTests.TestCertificados.Senha);
        });
        return services.BuildServiceProvider().GetRequiredService<INfseNacionalClient>();
    }

    private static EmitirNfseRequest RequestEmissao() => new()
    {
        NumeroDps = 1,
        Prestador = new Prestador { Cnpj = "11444777000161", CodigoMunicipio = "3106200", RazaoSocial = "Empresa" },
        Servico = new Servico { CodigoServico = "0107", Discriminacao = "Serviço", ValorServico = 100m, AliquotaIss = 0.02m }
    };

    [Fact]
    public async Task Emitir_Sucesso_RetornaChaveENumero()
    {
        var nfseXml = "<NFSe xmlns=\"http://www.sped.fazenda.gov.br/nfse\"><infNFSe><nNFSe>123</nNFSe></infNFSe></NFSe>";
        var body = $"{{\"chaveAcesso\":\"{new string('1', 50)}\",\"idDps\":\"DPS1\",\"nfseXmlGZipB64\":\"{GzipBase64.Compress(nfseXml)}\"}}";
        _server.Given(Request.Create().WithPath("/SefinNacional/nfse").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(200).WithBody(body));

        var r = await CriarClient().EmitirAsync(RequestEmissao());

        r.Sucesso.Should().BeTrue();
        r.Dados!.ChaveAcesso.Should().Be(new string('1', 50));
        r.Dados.Numero.Should().Be("123");
    }

    [Fact]
    public async Task Emitir_Erro400_RetornaErrosMapeados()
    {
        var body = "{\"erros\":[{\"codigo\":\"E0001\",\"descricao\":\"DPS inválida\"}]}";
        _server.Given(Request.Create().WithPath("/SefinNacional/nfse").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(400).WithBody(body));

        var r = await CriarClient().EmitirAsync(RequestEmissao());

        r.Sucesso.Should().BeFalse();
        r.Erros.Should().Contain(e => e.Codigo == "E0001");
    }

    [Fact]
    public async Task Emitir_DpsJaExistente_RetornaNotaSemReenviar()
    {
        var chave = new string('7', 50);
        var nfseXml = "<NFSe xmlns=\"http://www.sped.fazenda.gov.br/nfse\"><infNFSe><nNFSe>99</nNFSe></infNFSe></NFSe>";
        // GET /dps/{id} encontra a DPS; nenhum POST está mapeado — se o client
        // tentar reenviar, o teste falha (404 → Falha).
        _server.Given(Request.Create().WithPath("/SefinNacional/dps/*").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(200).WithBody($"{{\"chaveAcesso\":\"{chave}\"}}"));
        _server.Given(Request.Create().WithPath($"/SefinNacional/nfse/{chave}").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(200).WithBody(
                $"{{\"chaveAcesso\":\"{chave}\",\"nfseXmlGZipB64\":\"{GzipBase64.Compress(nfseXml)}\"}}"));

        var r = await CriarClient().EmitirAsync(RequestEmissao());

        r.Sucesso.Should().BeTrue();
        r.Codigo.Should().Be("JA_EMITIDA");
        r.Dados!.ChaveAcesso.Should().Be(chave);
        r.Dados.Numero.Should().Be("99");
        r.Dados.XmlEnviado.Should().BeNull();
    }

    [Fact]
    public async Task Consultar_NaoEncontrada_RetornaEncontradaFalse()
    {
        _server.Given(Request.Create().WithPath("/SefinNacional/nfse/*").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(404));

        var r = await CriarClient().ConsultarAsync(new ConsultarNfseRequest { ChaveAcesso = new string('1', 50) });

        r.Sucesso.Should().BeTrue();
        r.Dados!.Encontrada.Should().BeFalse();
    }

    [Fact]
    public async Task Cancelar_JaCancelada_TratadaComoSucesso()
    {
        var body = "{\"erro\":[{\"codigo\":\"135\",\"descricao\":\"NFS-e já cancelada\"}]}";
        _server.Given(Request.Create().WithPath("/SefinNacional/nfse/*/eventos").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(400).WithBody(body));

        var r = await CriarClient().CancelarAsync(new CancelarNfseRequest
        {
            ChaveAcesso = new string('1', 50),
            Justificativa = "Cancelamento por erro na emissão da nota"
        });

        r.Sucesso.Should().BeTrue();
        r.Dados!.JaCancelada.Should().BeTrue();
    }

    public void Dispose() => _server.Dispose();
}
