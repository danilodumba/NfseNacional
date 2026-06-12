using System.Globalization;
using System.Text;
using NfseNacional.Configuration;
using NfseNacional.Requests;

namespace NfseNacional.Xml;

/// <summary>
/// Monta o XML do pedido de registro de evento de cancelamento
/// (<c>pedRegEvento</c>, layout nacional versão 1.01, evento <c>e101101</c>).
/// </summary>
public static class PedRegEventoXmlBuilder
{
    private const string TpEventoCancelamento = "101101";
    private const string MotivoFallback = "Cancelamento a pedido do contribuinte";

    /// <summary>Resultado da montagem: XML e o identificador do pedido (<c>Id</c>).</summary>
    public readonly record struct PedRegEventoXml(string Xml, string IdPedReg);

    public static PedRegEventoXml Build(
        CancelarNfseRequest req,
        NfseNacionalOptions opts,
        string cnpjAutor,
        DateTimeOffset? agora = null)
    {
        var chave = XmlSanitizer.SomenteDigitos(req.ChaveAcesso);
        var idPedReg = $"PRE{chave}{TpEventoCancelamento}";
        var tpAmb = NfseXml.TpAmb(opts.Ambiente);
        var dhEvento = (agora ?? DateTimeOffset.UtcNow)
            .ToOffset(NfseXml.FusoBrasilia)
            .ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);

        var sb = new StringBuilder();
        sb.Append(NfseXml.Declaracao);
        sb.Append($"<pedRegEvento versao=\"1.01\" xmlns=\"{NfseXml.Namespace}\">");
        sb.Append($"<infPedReg Id=\"{idPedReg}\">");
        sb.Append($"<tpAmb>{tpAmb}</tpAmb>");
        sb.Append($"<verAplic>{XmlSanitizer.Sanitize(opts.VersaoAplicativo)}</verAplic>");
        sb.Append($"<dhEvento>{dhEvento}</dhEvento>");
        sb.Append($"<CNPJAutor>{XmlSanitizer.SomenteDigitos(cnpjAutor).PadLeft(14, '0')}</CNPJAutor>");
        sb.Append($"<chNFSe>{chave}</chNFSe>");
        sb.Append("<e101101>");
        sb.Append("<xDesc>Cancelamento de NFS-e</xDesc>");
        sb.Append($"<cMotivo>{(int)req.Motivo}</cMotivo>");
        sb.Append($"<xMotivo>{MontarXMotivo(req.Justificativa)}</xMotivo>");
        sb.Append("</e101101>");
        sb.Append("</infPedReg>");
        sb.Append("</pedRegEvento>");

        return new PedRegEventoXml(sb.ToString(), idPedReg);
    }

    private static string MontarXMotivo(string? motivo)
    {
        var texto = string.IsNullOrWhiteSpace(motivo) ? MotivoFallback : XmlSanitizer.Sanitize(motivo);
        if (texto.Length < 15)
            texto = $"{texto} - {MotivoFallback}".Trim();
        if (texto.Length > 255)
            texto = texto.Substring(0, 255);
        return texto;
    }
}
