using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NfseNacional.Clients.Dtos;
using NfseNacional.Configuration;
using NfseNacional.Exceptions;
using NfseNacional.Serialization;

namespace NfseNacional.Clients;

/// <summary>
/// Camada de comunicação HTTP com a NFS-e Nacional (ADN / SEFIN). Autenticação
/// via mTLS configurada no handler primário (ver DI). Não loga dados sensíveis.
/// </summary>
public sealed class NfseNacionalHttpClient
{
    /// <summary>Nome do <see cref="HttpClient"/> registrado no factory.</summary>
    public const string HttpClientName = "NfseNacional";

    private readonly HttpClient _http;
    private readonly NfseEndpointResolver _resolver;
    private readonly ILogger<NfseNacionalHttpClient> _logger;

    public NfseNacionalHttpClient(
        HttpClient http,
        IOptions<NfseNacionalOptions> options,
        ILogger<NfseNacionalHttpClient> logger)
    {
        _http = http;
        _logger = logger;
        var opts = options.Value;
        _resolver = new NfseEndpointResolver(opts.Ambiente, opts.UrlProducao, opts.UrlHomologacao);
        if (_http.Timeout != opts.Timeout && opts.Timeout > TimeSpan.Zero)
            _http.Timeout = opts.Timeout;
    }

    /// <summary>POST de emissão de DPS.</summary>
    internal Task<HttpRetorno<RetornoDps>> EmitirAsync(string dpsGzipB64, CancellationToken ct) =>
        EnviarAsync<RetornoDps>(
            HttpMethod.Post,
            _resolver.Emissao(),
            NfseSerializer.Serialize(new EnviarDpsRequest { DpsXmlGZipB64 = dpsGzipB64 }),
            ct);

    /// <summary>GET de consulta de NFS-e por chave.</summary>
    internal Task<HttpRetorno<RetornoDps>> ConsultarNfseAsync(string chaveAcesso, CancellationToken ct) =>
        EnviarAsync<RetornoDps>(HttpMethod.Get, _resolver.ConsultaNfse(chaveAcesso), null, ct);

    /// <summary>GET de consulta de DPS por identificador.</summary>
    internal Task<HttpRetorno<RetornoDps>> ConsultarDpsAsync(string idDps, CancellationToken ct) =>
        EnviarAsync<RetornoDps>(HttpMethod.Get, _resolver.ConsultaDps(idDps), null, ct);

    /// <summary>POST de registro de evento (cancelamento).</summary>
    internal Task<HttpRetorno<RetornoEvento>> EnviarEventoAsync(string chaveAcesso, string eventoGzipB64, CancellationToken ct) =>
        EnviarAsync<RetornoEvento>(
            HttpMethod.Post,
            _resolver.Eventos(chaveAcesso),
            NfseSerializer.Serialize(new EnviarEventoRequest { PedidoRegistroEventoXmlGZipB64 = eventoGzipB64 }),
            ct);

    private async Task<HttpRetorno<T>> EnviarAsync<T>(HttpMethod metodo, string url, string? body, CancellationToken ct)
        where T : class
    {
        using var request = new HttpRequestMessage(metodo, url);
        if (body is not null)
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");

        var cronometro = System.Diagnostics.Stopwatch.StartNew();
        _logger.LogInformation("NFS-e Nacional: {Metodo} {Url}", metodo, MascararUrl(url));

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, ct).ConfigureAwait(false);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new NfseNacionalException(TipoErroNfse.Timeout, "Timeout na comunicação com a NFS-e Nacional.", innerException: ex);
        }
        catch (HttpRequestException ex)
        {
            throw new NfseNacionalException(TipoErroNfse.ServicoIndisponivel, "Falha de comunicação com a NFS-e Nacional.", innerException: ex);
        }

        using (response)
        {
            var conteudo = await ReadBodyAsync(response, ct).ConfigureAwait(false);
            cronometro.Stop();
            _logger.LogInformation("NFS-e Nacional: status {Status} em {Elapsed}ms", (int)response.StatusCode, cronometro.ElapsedMilliseconds);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return new HttpRetorno<T>(response.StatusCode, null, conteudo);

            T? dto = null;
            if (!string.IsNullOrWhiteSpace(conteudo))
            {
                try
                {
                    dto = NfseSerializer.Deserialize<T>(conteudo);
                }
                catch (Exception ex)
                {
                    throw new NfseNacionalException(TipoErroNfse.Serializacao, "Falha ao desserializar a resposta da NFS-e Nacional.", innerException: ex);
                }
            }

            return new HttpRetorno<T>(response.StatusCode, dto, conteudo);
        }
    }

    private static async Task<string> ReadBodyAsync(HttpResponseMessage response, CancellationToken ct)
    {
#if NET8_0_OR_GREATER
        return await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
#else
        return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
    }

    private static readonly System.Text.RegularExpressions.Regex IdentificadorLongo =
        new("[0-9A-Za-z]{20,}", System.Text.RegularExpressions.RegexOptions.Compiled);

    /// <summary>
    /// Remove host e mascara identificadores longos (chave de acesso, idDps)
    /// no path, mantendo apenas um prefixo para correlação (RNF-001).
    /// </summary>
    internal static string MascararUrl(string url)
    {
        var idx = url.IndexOf("/SefinNacional/", StringComparison.OrdinalIgnoreCase);
        var path = idx < 0 ? url : url.Substring(idx);
        return IdentificadorLongo.Replace(path, m => m.Value.Substring(0, 8) + "***");
    }
}

/// <summary>Resultado bruto de uma chamada HTTP.</summary>
internal sealed record HttpRetorno<T>(HttpStatusCode StatusCode, T? Dto, string Body) where T : class
{
    public bool Sucesso => (int)StatusCode is >= 200 and < 300;
    public bool NaoEncontrado => StatusCode == HttpStatusCode.NotFound;
}
