namespace NfseNacional.Models;

/// <summary>Endereço nacional do tomador.</summary>
public sealed class Endereco
{
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Bairro { get; set; }

    /// <summary>Código IBGE (7 dígitos) do município.</summary>
    public string? CodigoMunicipio { get; set; }

    /// <summary>CEP (somente dígitos ou formatado).</summary>
    public string? Cep { get; set; }
}
