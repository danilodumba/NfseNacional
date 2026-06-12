using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace NfseNacional.Xml;

/// <summary>
/// Assinatura XML-DSig enveloped no padrão da NFS-e Nacional: RSA-SHA256
/// (default do .NET), transforms enveloped + C14N, certificado embutido em
/// <c>KeyInfo/X509Data</c>, <c>Signature</c> anexada como filho da raiz.
/// </summary>
public static class XmlSigner
{
    /// <summary>
    /// Assina <paramref name="xml"/> referenciando o elemento cujo <c>Id</c> é
    /// <paramref name="referenceId"/> e retorna o documento assinado.
    /// </summary>
    public static XmlDocument Sign(string xml, X509Certificate2 cert, string referenceId)
    {
        var doc = new XmlDocument { PreserveWhitespace = true };
        doc.LoadXml(xml);

        using var rsa = cert.GetRSAPrivateKey();
        var signedXml = new SignedXml(doc)
        {
            SigningKey = rsa
        };

        var reference = new Reference { Uri = "#" + referenceId };
        reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        reference.AddTransform(new XmlDsigC14NTransform());
        signedXml.AddReference(reference);

        var keyInfo = new KeyInfo();
        keyInfo.AddClause(new KeyInfoX509Data(cert));
        signedXml.KeyInfo = keyInfo;

        signedXml.ComputeSignature();
        var sigElement = signedXml.GetXml();

        doc.DocumentElement!.AppendChild(doc.ImportNode(sigElement, true));
        return doc;
    }
}
