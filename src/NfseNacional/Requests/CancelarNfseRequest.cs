using NfseNacional.Models;

namespace NfseNacional.Requests;

/// <summary>Solicitação de cancelamento de NFS-e (PRD RF-004).</summary>
public sealed class CancelarNfseRequest
{
    /// <summary>Chave de acesso (50 caracteres) da NFS-e a cancelar.</summary>
    public string ChaveAcesso { get; set; } = string.Empty;

    /// <summary>Motivo do cancelamento.</summary>
    public MotivoCancelamento Motivo { get; set; } = MotivoCancelamento.ErroNaEmissao;

    /// <summary>Justificativa textual (15 a 255 caracteres).</summary>
    public string Justificativa { get; set; } = string.Empty;

    /// <summary>CNPJ do autor do evento. Quando vazio, usa o CNPJ das opções.</summary>
    public string? CnpjAutor { get; set; }
}
