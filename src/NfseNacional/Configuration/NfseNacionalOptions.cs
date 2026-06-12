using NfseNacional.Certificates;

namespace NfseNacional.Configuration;

/// <summary>
/// Opções de configuração do cliente da NFS-e Nacional (PRD RF-001).
/// </summary>
public sealed class NfseNacionalOptions
{
    /// <summary>Ambiente alvo. Obrigatório.</summary>
    public AmbienteNfse Ambiente { get; set; } = AmbienteNfse.Homologacao;

    /// <summary>CNPJ do prestador (somente dígitos ou formatado).</summary>
    public string CnpjPrestador { get; set; } = string.Empty;

    /// <summary>Código IBGE (7 dígitos) do município do prestador.</summary>
    public string CodigoMunicipio { get; set; } = string.Empty;

    /// <summary>Certificado digital A1 usado para assinatura e mTLS.</summary>
    public CertificadoDigital? Certificado { get; set; }

    /// <summary>Série padrão da DPS. Default <c>00900</c>.</summary>
    public string Serie { get; set; } = "00900";

    /// <summary>
    /// Percentual total aproximado de tributos (<c>pTotTribSN</c>) emitido em
    /// <c>totTrib</c>. Default 6.00.
    /// </summary>
    public decimal PercentualTotalTributosSN { get; set; } = 6.00m;

    /// <summary>Versão do aplicativo enviada em <c>verAplic</c>.</summary>
    public string VersaoAplicativo { get; set; } = "NfseNacional.NET_0.1.0";

    /// <summary>Timeout das requisições HTTP. Default 60s.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>URL base de produção. Sobrescreve o default quando informada.</summary>
    public string? UrlProducao { get; set; }

    /// <summary>URL base de homologação. Sobrescreve o default quando informada.</summary>
    public string? UrlHomologacao { get; set; }
}
