using System.Globalization;
using System.Text.RegularExpressions;

namespace NfseNacional.Xml;

/// <summary>Utilidades de saneamento e formatação para montagem de XML.</summary>
public static class XmlSanitizer
{
    private static readonly Regex NaoDigitos = new("[^0-9]", RegexOptions.Compiled);

    /// <summary>Remove tudo que não for dígito.</summary>
    public static string SomenteDigitos(string? valor) =>
        string.IsNullOrEmpty(valor) ? string.Empty : NaoDigitos.Replace(valor, string.Empty);

    /// <summary>Escapa <c>&amp;</c> e remove caracteres perigosos para XML.</summary>
    public static string Sanitize(string? valor)
    {
        if (string.IsNullOrEmpty(valor))
            return string.Empty;

        return valor
            .Replace("&", "&amp;")
            .Replace("<", string.Empty)
            .Replace(">", string.Empty)
            .Replace("\"", string.Empty)
            .Replace("/", string.Empty)
            .Trim();
    }

    /// <summary>Formata decimal com ponto e duas casas (cultura invariante).</summary>
    public static string DecimalPonto(decimal valor) =>
        valor.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Validação simples de e-mail.</summary>
    public static bool EmailValido(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        var valor = email!.Trim();
        var at = valor.IndexOf('@');
        if (at <= 0 || at == valor.Length - 1)
            return false;
        return valor.IndexOf('.', at) > at;
    }
}
