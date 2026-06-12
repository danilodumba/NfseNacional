namespace NfseNacional.Requests;

/// <summary>Solicitação de obtenção do documento da NFS-e (PRD RF-012).</summary>
public sealed class ObterDocumentoRequest
{
    /// <summary>Chave de acesso (50 caracteres) da NFS-e.</summary>
    public string ChaveAcesso { get; set; } = string.Empty;
}
