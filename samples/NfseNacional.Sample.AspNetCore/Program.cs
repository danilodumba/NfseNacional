using NfseNacional.Certificates;
using NfseNacional.Clients;
using NfseNacional.Configuration;
using NfseNacional.DependencyInjection;
using NfseNacional.Requests;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNfseNacional(o =>
{
    o.Ambiente = AmbienteNfse.Homologacao;
    o.CnpjPrestador = builder.Configuration["Nfse:CnpjPrestador"] ?? "12345678000199";
    o.CodigoMunicipio = builder.Configuration["Nfse:CodigoMunicipio"] ?? "3106200";
    var certPath = builder.Configuration["Nfse:CertificadoPath"];
    var certSenha = builder.Configuration["Nfse:CertificadoSenha"];
    if (!string.IsNullOrWhiteSpace(certPath) && !string.IsNullOrWhiteSpace(certSenha))
        o.Certificado = CertificadoDigital.FromPfx(certPath!, certSenha!);
});

var app = builder.Build();

// POST /nfse — emite uma NFS-e a partir do corpo enviado.
app.MapPost("/nfse", async (EmitirNfseRequest request, INfseNacionalClient client, CancellationToken ct) =>
{
    var resultado = await client.EmitirAsync(request, ct);
    return resultado.Sucesso
        ? Results.Ok(resultado.Dados)
        : Results.BadRequest(resultado.Erros);
});

// GET /nfse/{chave} — consulta por chave de acesso.
app.MapGet("/nfse/{chave}", async (string chave, INfseNacionalClient client, CancellationToken ct) =>
{
    var resultado = await client.ConsultarAsync(new ConsultarNfseRequest { ChaveAcesso = chave }, ct);
    return resultado.Sucesso && resultado.Dados!.Encontrada
        ? Results.Ok(resultado.Dados)
        : Results.NotFound(resultado.Erros);
});

app.Run();
