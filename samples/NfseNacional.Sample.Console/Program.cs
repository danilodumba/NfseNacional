using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NfseNacional.Certificates;
using NfseNacional.Clients;
using NfseNacional.Configuration;
using NfseNacional.DependencyInjection;
using NfseNacional.Models;
using NfseNacional.Requests;

// Exemplo de emissão em homologação.
// Defina as variáveis de ambiente NFSE_CERT_PATH e NFSE_CERT_SENHA.
var certPath = Environment.GetEnvironmentVariable("NFSE_CERT_PATH");
var certSenha = Environment.GetEnvironmentVariable("NFSE_CERT_SENHA");

if (string.IsNullOrWhiteSpace(certPath) || string.IsNullOrWhiteSpace(certSenha))
{
    Console.WriteLine("Defina NFSE_CERT_PATH e NFSE_CERT_SENHA para executar o exemplo.");
    return;
}

var services = new ServiceCollection();
services.AddLogging(b => b.AddSimpleConsole().SetMinimumLevel(LogLevel.Information));
services.AddNfseNacional(o =>
{
    o.Ambiente = AmbienteNfse.Homologacao;
    o.CnpjPrestador = "12345678000199";
    o.CodigoMunicipio = "3106200";
    o.Certificado = CertificadoDigital.FromPfx(certPath!, certSenha!);
    o.Timeout = TimeSpan.FromSeconds(30);
});

var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<INfseNacionalClient>();

var resultado = await client.EmitirAsync(new EmitirNfseRequest
{
    NumeroDps = 1,
    Prestador = new Prestador
    {
        Cnpj = "12345678000199",
        InscricaoMunicipal = "123456",
        CodigoMunicipio = "3106200",
        RazaoSocial = "Empresa Exemplo Ltda"
    },
    Tomador = new Tomador
    {
        CpfCnpj = "52998224725",
        RazaoSocial = "Cliente Exemplo",
        Email = "cliente@exemplo.com.br"
    },
    Servico = new Servico
    {
        CodigoServico = "0107",
        Discriminacao = "Desenvolvimento de software sob encomenda",
        CodigoMunicipioPrestacao = "3106200",
        ValorServico = 1500.00m,
        AliquotaIss = 0.02m,
        IssRetido = false
    }
});

if (resultado.Sucesso)
{
    Console.WriteLine($"NFS-e emitida. Chave: {resultado.Dados?.ChaveAcesso} | Número: {resultado.Dados?.Numero}");
}
else
{
    Console.WriteLine("Falha na emissão:");
    foreach (var erro in resultado.Erros)
        Console.WriteLine($"  {erro}");
}
