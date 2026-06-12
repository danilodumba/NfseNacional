using System.Xml;

namespace NfseNacional.Clients;

/// <summary>Extrai campos de interesse dos XML de NFS-e e de evento (ignora namespace).</summary>
internal static class NfseXmlReader
{
    /// <summary>Faz o parse uma única vez; retorna null para XML vazio/inválido.</summary>
    public static XmlDocument? Parse(string? xml)
    {
        if (string.IsNullOrWhiteSpace(xml))
            return null;

        try
        {
            var doc = new XmlDocument();
            doc.LoadXml(xml);
            return doc;
        }
        catch (XmlException)
        {
            return null;
        }
    }

    public static string? Valor(XmlDocument? doc, params string[] nomesLocais)
    {
        if (doc is null)
            return null;

        foreach (var nome in nomesLocais)
        {
            var valor = Buscar(doc.DocumentElement, nome);
            if (!string.IsNullOrWhiteSpace(valor))
                return valor;
        }
        return null;
    }

    public static string? Valor(string? xml, params string[] nomesLocais) =>
        Valor(Parse(xml), nomesLocais);

    private static string? Buscar(XmlNode? no, string nomeLocal)
    {
        if (no is null)
            return null;

        if (no.LocalName == nomeLocal && no.NodeType == XmlNodeType.Element && !string.IsNullOrWhiteSpace(no.InnerText))
            return no.InnerText.Trim();

        foreach (XmlNode filho in no.ChildNodes)
        {
            var r = Buscar(filho, nomeLocal);
            if (r is not null)
                return r;
        }
        return null;
    }
}
