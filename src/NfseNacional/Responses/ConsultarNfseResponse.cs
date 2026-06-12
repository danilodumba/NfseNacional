namespace NfseNacional.Responses;

/// <summary>Resposta da consulta de NFS-e.</summary>
public sealed record ConsultarNfseResponse
{
    /// <summary>Indica se a nota foi encontrada.</summary>
    public bool Encontrada { get; init; }

    public string? ChaveAcesso { get; init; }
    public string? Numero { get; init; }

    /// <summary>XML da NFS-e retornado (descomprimido).</summary>
    public string? XmlRetorno { get; init; }
}
