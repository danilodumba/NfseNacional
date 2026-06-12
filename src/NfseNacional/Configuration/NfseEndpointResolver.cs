namespace NfseNacional.Configuration;

/// <summary>
/// Resolve as URLs dos serviços da NFS-e Nacional (ADN / SEFIN) por ambiente,
/// permitindo override manual (PRD RF-009).
/// </summary>
public sealed class NfseEndpointResolver
{
    /// <summary>URL base padrão de produção.</summary>
    public const string UrlProducaoPadrao = "https://sefin.nfse.gov.br";

    /// <summary>URL base padrão de homologação.</summary>
    public const string UrlHomologacaoPadrao = "https://sefin.producaorestrita.nfse.gov.br";

    private readonly string _baseUrl;

    public NfseEndpointResolver(AmbienteNfse ambiente, string? urlProducao = null, string? urlHomologacao = null)
    {
        _baseUrl = ambiente == AmbienteNfse.Producao
            ? (string.IsNullOrWhiteSpace(urlProducao) ? UrlProducaoPadrao : urlProducao!)
            : (string.IsNullOrWhiteSpace(urlHomologacao) ? UrlHomologacaoPadrao : urlHomologacao!);
        _baseUrl = _baseUrl.TrimEnd('/');
    }

    /// <summary>URL base resolvida para o ambiente.</summary>
    public string BaseUrl => _baseUrl;

    /// <summary>POST de emissão de DPS.</summary>
    public string Emissao() => $"{_baseUrl}/SefinNacional/nfse";

    /// <summary>GET de consulta de NFS-e pela chave de acesso (50 caracteres).</summary>
    public string ConsultaNfse(string chaveAcesso) => $"{_baseUrl}/SefinNacional/nfse/{chaveAcesso}";

    /// <summary>GET de consulta de DPS pelo identificador.</summary>
    public string ConsultaDps(string idDps) => $"{_baseUrl}/SefinNacional/dps/{idDps}";

    /// <summary>POST de registro de evento (ex.: cancelamento) para a chave informada.</summary>
    public string Eventos(string chaveAcesso) => $"{_baseUrl}/SefinNacional/nfse/{chaveAcesso}/eventos";
}
