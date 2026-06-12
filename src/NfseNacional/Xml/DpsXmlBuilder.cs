using System.Globalization;
using System.Text;
using NfseNacional.Configuration;
using NfseNacional.Requests;

namespace NfseNacional.Xml;

/// <summary>
/// Monta o XML da DPS (Declaração de Prestação de Serviços) no layout nacional
/// (namespace <c>http://www.sped.fazenda.gov.br/nfse</c>, versão 1.00).
/// </summary>
public static class DpsXmlBuilder
{
    /// <summary>Resultado da montagem: XML e o identificador da DPS.</summary>
    public readonly record struct DpsXml(string Xml, string IdDps);

    public static DpsXml Build(EmitirNfseRequest req, NfseNacionalOptions opts, DateTimeOffset? agora = null)
    {
        var prest = req.Prestador;
        var serv = req.Servico;

        var cMun = XmlSanitizer.SomenteDigitos(prest.CodigoMunicipio).PadLeft(7, '0');
        var doc = XmlSanitizer.SomenteDigitos(prest.Cnpj);
        // tpInsc: 1 = CPF (pessoa física), 2 = CNPJ (pessoa jurídica).
        var tpInsc = doc.Length == 14 ? "2" : "1";
        var docPadded = doc.PadLeft(14, '0');
        var serie = (string.IsNullOrWhiteSpace(req.Serie) ? opts.Serie : req.Serie!).Trim();
        var nDps = req.NumeroDps.ToString(CultureInfo.InvariantCulture).PadLeft(15, '0');
        var idDps = $"DPS{cMun}{tpInsc}{docPadded}{serie}{nDps}";

        var tpAmb = NfseXml.TpAmb(opts.Ambiente);

        // dhEmi não pode ser futuro (E0015): usa o instante atual no fuso de Brasília.
        var emissao = (agora ?? DateTimeOffset.UtcNow).ToOffset(NfseXml.FusoBrasilia);
        var dhEmi = emissao.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);

        var competencia = (req.DataCompetencia ?? emissao.DateTime).Date;
        if (competencia > emissao.Date)
            competencia = emissao.Date;
        var dCompet = competencia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var sb = new StringBuilder();
        sb.Append(NfseXml.Declaracao);
        sb.Append($"<DPS versao=\"1.00\" xmlns=\"{NfseXml.Namespace}\">");
        sb.Append($"<infDPS Id=\"{idDps}\">");
        sb.Append($"<tpAmb>{tpAmb}</tpAmb>");
        sb.Append($"<dhEmi>{dhEmi}</dhEmi>");
        sb.Append($"<verAplic>{XmlSanitizer.Sanitize(opts.VersaoAplicativo)}</verAplic>");
        sb.Append($"<serie>{serie}</serie>");
        sb.Append($"<nDPS>{req.NumeroDps.ToString(CultureInfo.InvariantCulture)}</nDPS>");
        sb.Append($"<dCompet>{dCompet}</dCompet>");
        sb.Append("<tpEmit>1</tpEmit>");
        sb.Append($"<cLocEmi>{cMun}</cLocEmi>");

        AppendPrestador(sb, req, opts, tpInsc, docPadded);
        AppendTomador(sb, req);
        AppendServico(sb, serv, cMun);
        AppendValores(sb, serv, opts);

        sb.Append("</infDPS>");
        sb.Append("</DPS>");

        return new DpsXml(sb.ToString(), idDps);
    }

    private static void AppendPrestador(StringBuilder sb, EmitirNfseRequest req, NfseNacionalOptions opts, string tpInsc, string docPadded)
    {
        var p = req.Prestador;
        sb.Append("<prest>");
        if (tpInsc == "2")
            sb.Append($"<CNPJ>{docPadded}</CNPJ>");
        else
            sb.Append($"<CPF>{docPadded.Substring(3, 11)}</CPF>");
        if (opts.Ambiente == AmbienteNfse.Producao && !string.IsNullOrWhiteSpace(p.InscricaoMunicipal))
            sb.Append($"<IM>{XmlSanitizer.SomenteDigitos(p.InscricaoMunicipal)}</IM>");
        if (!string.IsNullOrWhiteSpace(p.Telefone))
            sb.Append($"<fone>{XmlSanitizer.SomenteDigitos(p.Telefone)}</fone>");
        if (XmlSanitizer.EmailValido(p.Email))
            sb.Append($"<email>{XmlSanitizer.Sanitize(p.Email)}</email>");

        // opSimpNac: 3 = optante ME/EPP, 1 = não optante; regApTribSN sempre 1;
        // regEspTrib do cadastro, zerado para optantes.
        sb.Append("<regTrib>");
        sb.Append(p.OptanteSimplesNacional ? "<opSimpNac>3</opSimpNac>" : "<opSimpNac>1</opSimpNac>");
        sb.Append("<regApTribSN>1</regApTribSN>");
        var regEspTrib = p.OptanteSimplesNacional ? 0 : p.RegimeEspecialTributacao;
        sb.Append($"<regEspTrib>{regEspTrib}</regEspTrib>");
        sb.Append("</regTrib>");
        sb.Append("</prest>");
    }

    private static void AppendTomador(StringBuilder sb, EmitirNfseRequest req)
    {
        var t = req.Tomador;
        if (t is null || string.IsNullOrWhiteSpace(t.CpfCnpj))
            return;

        var doc = XmlSanitizer.SomenteDigitos(t.CpfCnpj);
        sb.Append("<toma>");
        if (doc.Length > 11)
            sb.Append($"<CNPJ>{doc.PadLeft(14, '0')}</CNPJ>");
        else
            sb.Append($"<CPF>{doc.PadLeft(11, '0')}</CPF>");
        if (!string.IsNullOrWhiteSpace(t.RazaoSocial))
            sb.Append($"<xNome>{XmlSanitizer.Sanitize(t.RazaoSocial)}</xNome>");

        var end = t.Endereco;
        if (end is not null && !string.IsNullOrWhiteSpace(end.CodigoMunicipio))
        {
            sb.Append("<end><endNac>");
            sb.Append($"<cMun>{XmlSanitizer.SomenteDigitos(end.CodigoMunicipio).PadLeft(7, '0')}</cMun>");
            if (!string.IsNullOrWhiteSpace(end.Cep))
                sb.Append($"<CEP>{XmlSanitizer.SomenteDigitos(end.Cep).PadLeft(8, '0')}</CEP>");
            sb.Append("</endNac>");
            if (!string.IsNullOrWhiteSpace(end.Logradouro))
                sb.Append($"<xLgr>{XmlSanitizer.Sanitize(end.Logradouro)}</xLgr>");
            if (!string.IsNullOrWhiteSpace(end.Numero))
                sb.Append($"<nro>{XmlSanitizer.Sanitize(end.Numero)}</nro>");
            if (!string.IsNullOrWhiteSpace(end.Bairro))
                sb.Append($"<xBairro>{XmlSanitizer.Sanitize(end.Bairro)}</xBairro>");
            sb.Append("</end>");
        }

        if (!string.IsNullOrWhiteSpace(t.Telefone))
            sb.Append($"<fone>{XmlSanitizer.SomenteDigitos(t.Telefone)}</fone>");
        if (XmlSanitizer.EmailValido(t.Email))
            sb.Append($"<email>{XmlSanitizer.Sanitize(t.Email)}</email>");
        sb.Append("</toma>");
    }

    private static void AppendServico(StringBuilder sb, Models.Servico serv, string cMunEmi)
    {
        var cLocPrest = string.IsNullOrWhiteSpace(serv.CodigoMunicipioPrestacao)
            ? cMunEmi
            : XmlSanitizer.SomenteDigitos(serv.CodigoMunicipioPrestacao).PadLeft(7, '0');

        sb.Append("<serv>");
        sb.Append($"<locPrest><cLocPrestacao>{cLocPrest}</cLocPrestacao></locPrest>");
        sb.Append("<cServ>");
        sb.Append($"<cTribNac>{XmlSanitizer.SomenteDigitos(serv.CodigoServico)}</cTribNac>");
        sb.Append("<cTribMun>001</cTribMun>");
        sb.Append($"<xDescServ>{XmlSanitizer.Sanitize(serv.Discriminacao)}</xDescServ>");
        sb.Append("</cServ>");
        sb.Append("</serv>");
    }

    private static void AppendValores(StringBuilder sb, Models.Servico serv, NfseNacionalOptions opts)
    {
        sb.Append("<valores>");
        sb.Append($"<vServPrest><vServ>{XmlSanitizer.DecimalPonto(serv.ValorServico)}</vServ></vServPrest>");
        sb.Append("<trib><tribMun>");
        sb.Append("<tribISSQN>1</tribISSQN>");
        // tpRetISSQN: 1 = não retido, 2 = retido pelo tomador.
        sb.Append(serv.IssRetido ? "<tpRetISSQN>2</tpRetISSQN>" : "<tpRetISSQN>1</tpRetISSQN>");
        // pAliq somente quando há retenção, em fração (0.02 = 2%), como aceito em produção.
        if (serv.IssRetido && serv.AliquotaIss is { } aliquota)
            sb.Append($"<pAliq>{XmlSanitizer.DecimalPonto(aliquota)}</pAliq>");
        sb.Append("</tribMun>");
        sb.Append($"<totTrib><pTotTribSN>{XmlSanitizer.DecimalPonto(opts.PercentualTotalTributosSN)}</pTotTribSN></totTrib>");
        sb.Append("</trib>");
        sb.Append("</valores>");
    }
}
