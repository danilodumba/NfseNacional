using NfseNacional.Xml;

namespace NfseNacional.Validation;

/// <summary>Validação de CPF/CNPJ com dígitos verificadores.</summary>
public static class DocumentoFiscalValidator
{
    public static bool CnpjValido(string? cnpj)
    {
        var d = XmlSanitizer.SomenteDigitos(cnpj);
        if (d.Length != 14 || TodosIguais(d))
            return false;

        int[] m1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] m2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        var dig1 = CalcularDigito(d, m1);
        var dig2 = CalcularDigito(d.Substring(0, 12) + dig1, m2);
        return d.EndsWith($"{dig1}{dig2}", StringComparison.Ordinal);
    }

    public static bool CpfValido(string? cpf)
    {
        var d = XmlSanitizer.SomenteDigitos(cpf);
        if (d.Length != 11 || TodosIguais(d))
            return false;

        int[] m1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] m2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        var dig1 = CalcularDigito(d.Substring(0, 9), m1);
        var dig2 = CalcularDigito(d.Substring(0, 9) + dig1, m2);
        return d.EndsWith($"{dig1}{dig2}", StringComparison.Ordinal);
    }

    /// <summary>Valida CPF (11) ou CNPJ (14) conforme o tamanho.</summary>
    public static bool CpfOuCnpjValido(string? documento)
    {
        var d = XmlSanitizer.SomenteDigitos(documento);
        return d.Length switch
        {
            11 => CpfValido(d),
            14 => CnpjValido(d),
            _ => false
        };
    }

    /// <summary>Código IBGE de município: 7 dígitos.</summary>
    public static bool IbgeValido(string? codigo)
    {
        var d = XmlSanitizer.SomenteDigitos(codigo);
        return d.Length == 7 && d != "0000000";
    }

    private static int CalcularDigito(string baseDigitos, int[] multiplicadores)
    {
        var soma = 0;
        for (var i = 0; i < multiplicadores.Length; i++)
            soma += (baseDigitos[i] - '0') * multiplicadores[i];
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    private static bool TodosIguais(string d)
    {
        for (var i = 1; i < d.Length; i++)
            if (d[i] != d[0])
                return false;
        return true;
    }
}
