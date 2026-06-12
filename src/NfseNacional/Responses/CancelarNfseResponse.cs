namespace NfseNacional.Responses;

/// <summary>Resposta do cancelamento de NFS-e.</summary>
public sealed record CancelarNfseResponse
{
    /// <summary>Número do protocolo do evento de cancelamento.</summary>
    public string? NumeroProtocolo { get; init; }

    /// <summary>Indica que a nota já estava cancelada (cStat 135/573/E0840).</summary>
    public bool JaCancelada { get; init; }

    /// <summary>XML do pedido de evento enviado.</summary>
    public string? XmlEnviado { get; init; }

    /// <summary>XML do evento retornado (descomprimido).</summary>
    public string? XmlRetorno { get; init; }
}
