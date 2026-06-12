namespace NfseNacional.Responses;

/// <summary>Resposta da emissão de NFS-e.</summary>
public sealed record EmitirNfseResponse
{
    /// <summary>Chave de acesso (50 caracteres) da NFS-e emitida.</summary>
    public string? ChaveAcesso { get; init; }

    /// <summary>Número da NFS-e, quando extraído do XML de retorno.</summary>
    public string? Numero { get; init; }

    /// <summary>Código de verificação, quando disponível.</summary>
    public string? CodigoVerificacao { get; init; }

    /// <summary>Identificador da DPS enviado (<c>idDps</c>).</summary>
    public string? IdDps { get; init; }

    /// <summary>XML da DPS assinada enviada ao serviço.</summary>
    public string? XmlEnviado { get; init; }

    /// <summary>XML da NFS-e retornado pelo serviço (descomprimido).</summary>
    public string? XmlRetorno { get; init; }
}
