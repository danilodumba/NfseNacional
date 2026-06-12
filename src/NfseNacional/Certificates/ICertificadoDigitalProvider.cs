using System.Security.Cryptography.X509Certificates;

namespace NfseNacional.Certificates;

/// <summary>Fornece o <see cref="X509Certificate2"/> ativo para assinatura e mTLS.</summary>
public interface ICertificadoDigitalProvider
{
    /// <summary>
    /// Retorna o certificado carregado. A instância é reutilizada (cache) e não
    /// deve ser disposta pelo chamador.
    /// </summary>
    X509Certificate2 ObterCertificado();
}
