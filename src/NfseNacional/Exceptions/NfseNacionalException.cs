using System.Net;

namespace NfseNacional.Exceptions;

/// <summary>
/// Exceção lançada em falhas técnicas duras (certificado, serialização,
/// comunicação). Erros de negócio são reportados via
/// <see cref="Common.NfseResult{T}"/>, não por exceção.
/// </summary>
public class NfseNacionalException : Exception
{
    public NfseNacionalException(
        TipoErroNfse tipo,
        string mensagem,
        string? codigo = null,
        HttpStatusCode? statusCode = null,
        Exception? innerException = null)
        : base(mensagem, innerException)
    {
        Tipo = tipo;
        Codigo = codigo;
        StatusCode = statusCode;
    }

    /// <summary>Código do erro, quando disponível.</summary>
    public string? Codigo { get; }

    /// <summary>Categoria do erro.</summary>
    public TipoErroNfse Tipo { get; }

    /// <summary>Status HTTP associado, quando o erro origina de uma resposta.</summary>
    public HttpStatusCode? StatusCode { get; }
}

/// <summary>Erro específico de carregamento ou uso do certificado digital.</summary>
public sealed class CertificadoException : NfseNacionalException
{
    public CertificadoException(string mensagem, Exception? innerException = null)
        : base(TipoErroNfse.Certificado, mensagem, innerException: innerException)
    {
    }
}
