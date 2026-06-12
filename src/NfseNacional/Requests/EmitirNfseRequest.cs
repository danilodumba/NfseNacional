using NfseNacional.Models;

namespace NfseNacional.Requests;

/// <summary>Solicitação de emissão de NFS-e (PRD RF-002).</summary>
public sealed class EmitirNfseRequest
{
    /// <summary>Número sequencial da DPS (<c>nDPS</c>).</summary>
    public long NumeroDps { get; set; }

    /// <summary>Série da DPS. Quando vazio, usa a série padrão das opções.</summary>
    public string? Serie { get; set; }

    /// <summary>Data de competência. Quando nula, usa a data de emissão.</summary>
    public DateTime? DataCompetencia { get; set; }

    public Prestador Prestador { get; set; } = new();
    public Tomador? Tomador { get; set; }
    public Servico Servico { get; set; } = new();
}
