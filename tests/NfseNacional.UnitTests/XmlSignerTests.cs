using System.Security.Cryptography.Xml;
using System.Xml;
using FluentAssertions;
using NfseNacional.Certificates;
using NfseNacional.Xml;
using Xunit;

namespace NfseNacional.UnitTests;

public class XmlSignerTests
{
    [Fact]
    public void Sign_AdicionaSignature_ComReferenceParaId_EVerificavel()
    {
        var cert = CertificadoDigital.FromPfx(TestCertificados.GerarPfx(), TestCertificados.Senha).Carregar();
        const string id = "DPS31062002114447770001610090000000000000042";
        var xml = $"<DPS versao=\"1.00\" xmlns=\"http://www.sped.fazenda.gov.br/nfse\"><infDPS Id=\"{id}\"><tpAmb>2</tpAmb></infDPS></DPS>";

        var doc = XmlSigner.Sign(xml, cert, id);

        var sig = doc.GetElementsByTagName("Signature");
        sig.Count.Should().BeGreaterThan(0);

        var reference = doc.GetElementsByTagName("Reference")[0]!;
        reference.Attributes!["URI"]!.Value.Should().Be("#" + id);

        // A assinatura deve ser criptograficamente válida.
        var signedXml = new SignedXml(doc);
        signedXml.LoadXml((XmlElement)doc.GetElementsByTagName("Signature")[0]!);
        signedXml.CheckSignature(cert, verifySignatureOnly: true).Should().BeTrue();

        // RSA-SHA256 (default .NET, igual à referência de produção) — não SHA1.
        signedXml.SignedInfo!.SignatureMethod.Should().Be(SignedXml.XmlDsigRSASHA256Url);

        cert.Dispose();
    }
}
