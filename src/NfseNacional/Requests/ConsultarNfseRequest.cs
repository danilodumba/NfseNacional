namespace NfseNacional.Requests;

/// <summary>Solicitação de consulta de NFS-e (PRD RF-003).</summary>
public sealed class ConsultarNfseRequest
{
    /// <summary>Chave de acesso (50 caracteres) da NFS-e.</summary>
    public string? ChaveAcesso { get; set; }

    /// <summary>Identificador da DPS (<c>idDps</c>), alternativa à chave.</summary>
    public string? IdDps { get; set; }
}
