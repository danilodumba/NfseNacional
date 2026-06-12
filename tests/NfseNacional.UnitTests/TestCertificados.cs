using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace NfseNacional.UnitTests;

/// <summary>Gera certificados A1 auto-assinados para testes.</summary>
internal static class TestCertificados
{
    public const string Senha = "teste123";

    public static byte[] GerarPfx(DateTimeOffset? notBefore = null, DateTimeOffset? notAfter = null)
    {
        using var rsa = RSA.Create(2048);
        var req = new CertificateRequest("CN=NFSe Teste", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var cert = req.CreateSelfSigned(
            notBefore ?? DateTimeOffset.UtcNow.AddDays(-1),
            notAfter ?? DateTimeOffset.UtcNow.AddYears(1));
        return cert.Export(X509ContentType.Pfx, Senha);
    }
}
