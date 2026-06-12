using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;
using NfseNacional.Configuration;
using NfseNacional.Exceptions;

namespace NfseNacional.Certificates;

/// <summary>
/// Carrega e mantém em cache o certificado A1 configurado. Registrado como
/// singleton: a carga (cara) ocorre uma vez por processo.
/// </summary>
public sealed class CertificadoDigitalProvider : ICertificadoDigitalProvider, IDisposable
{
    private readonly CertificadoDigital _certificado;
    private readonly object _gate = new();
    private X509Certificate2? _cache;

    public CertificadoDigitalProvider(IOptions<NfseNacionalOptions> options)
    {
        _certificado = options.Value.Certificado
            ?? throw new CertificadoException("Certificado digital não configurado em NfseNacionalOptions.");
    }

    public X509Certificate2 ObterCertificado()
    {
        if (_cache is not null)
            return _cache;

        lock (_gate)
        {
            _cache ??= _certificado.Carregar();
            return _cache;
        }
    }

    public void Dispose()
    {
        _cache?.Dispose();
        _cache = null;
    }
}
