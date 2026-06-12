using System.Security.Cryptography.X509Certificates;
using NfseNacional.Exceptions;

namespace NfseNacional.Certificates;

/// <summary>
/// Value object que encapsula um certificado digital A1 (PFX/PKCS#12). Isola o
/// <see cref="X509Certificate2"/>, jamais expõe a senha em logs ou
/// <see cref="ToString"/> (RNF-001 / RN-001).
/// </summary>
public sealed class CertificadoDigital
{
    private readonly byte[] _pfxBytes;
    private readonly string _senha;

    private CertificadoDigital(byte[] pfxBytes, string senha)
    {
        _pfxBytes = pfxBytes;
        _senha = senha;
    }

    /// <summary>Cria a partir de um arquivo PFX em disco.</summary>
    public static CertificadoDigital FromPfx(string caminho, string senha)
    {
        if (string.IsNullOrWhiteSpace(caminho))
            throw new CertificadoException("Caminho do certificado não informado.");
        if (!File.Exists(caminho))
            throw new CertificadoException($"Certificado não encontrado em '{caminho}'.");

        return new CertificadoDigital(File.ReadAllBytes(caminho), senha ?? string.Empty);
    }

    /// <summary>Cria a partir dos bytes de um PFX em memória.</summary>
    public static CertificadoDigital FromPfx(byte[] pfxBytes, string senha)
    {
        if (pfxBytes is null || pfxBytes.Length == 0)
            throw new CertificadoException("Bytes do certificado não informados.");

        return new CertificadoDigital((byte[])pfxBytes.Clone(), senha ?? string.Empty);
    }

    /// <summary>
    /// Carrega o <see cref="X509Certificate2"/>. O chamador é responsável por
    /// dispor a instância. Lança <see cref="CertificadoException"/> em senha
    /// incorreta, certificado expirado ou sem chave privada.
    /// </summary>
    public X509Certificate2 Carregar()
    {
        const X509KeyStorageFlags flags = X509KeyStorageFlags.MachineKeySet
            | X509KeyStorageFlags.PersistKeySet
            | X509KeyStorageFlags.Exportable;

        X509Certificate2 cert;
        try
        {
#if NET9_0_OR_GREATER
            cert = X509CertificateLoader.LoadPkcs12(_pfxBytes, _senha, flags);
#else
            cert = new X509Certificate2(_pfxBytes, _senha, flags);
#endif
        }
        catch (Exception ex)
        {
            throw new CertificadoException(
                "Falha ao carregar o certificado digital. Verifique o arquivo e a senha.", ex);
        }

        var agora = DateTime.Now;
        if (agora < cert.NotBefore || agora > cert.NotAfter)
        {
            var validade = cert.NotAfter;
            cert.Dispose();
            throw new CertificadoException(
                $"Certificado fora do período de validade (expira em {validade:dd/MM/yyyy}).");
        }

        if (!cert.HasPrivateKey)
        {
            cert.Dispose();
            throw new CertificadoException("Certificado não possui chave privada (necessária para assinatura/mTLS).");
        }

        return cert;
    }

    public override string ToString() => "CertificadoDigital(A1, senha oculta)";
}
