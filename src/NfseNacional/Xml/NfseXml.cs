using NfseNacional.Configuration;

namespace NfseNacional.Xml;

/// <summary>Constantes compartilhadas do layout nacional.</summary>
internal static class NfseXml
{
    public const string Namespace = "http://www.sped.fazenda.gov.br/nfse";
    public const string Declaracao = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>";

    public static readonly TimeSpan FusoBrasilia = TimeSpan.FromHours(-3);

    public static string TpAmb(AmbienteNfse ambiente) =>
        ambiente == AmbienteNfse.Producao ? "1" : "2";
}
