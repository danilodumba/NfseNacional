namespace NfseNacional.Responses;

/// <summary>Resposta da obtenção do documento da NFS-e.</summary>
public sealed record ObterDocumentoResponse
{
    public string? ChaveAcesso { get; init; }

    /// <summary>XML da NFS-e (descomprimido).</summary>
    public string? Xml { get; init; }

    /// <summary>Link público de consulta, quando aplicável.</summary>
    public string? Link { get; init; }
}
