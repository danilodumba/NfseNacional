namespace NfseNacional.Models;

/// <summary>Dados do prestador/emitente da NFS-e.</summary>
public sealed class Prestador
{
    /// <summary>CNPJ (14 dígitos) ou CPF (11 dígitos) do prestador.</summary>
    public string Cnpj { get; set; } = string.Empty;

    /// <summary>Inscrição municipal (obrigatória em produção).</summary>
    public string? InscricaoMunicipal { get; set; }

    /// <summary>Código IBGE (7 dígitos) do município do prestador.</summary>
    public string CodigoMunicipio { get; set; } = string.Empty;

    /// <summary>Razão social do prestador.</summary>
    public string RazaoSocial { get; set; } = string.Empty;

    public string? Telefone { get; set; }
    public string? Email { get; set; }

    /// <summary>
    /// Indica se o prestador é optante pelo Simples Nacional
    /// (<c>opSimpNac</c>: 3 = optante ME/EPP; 1 = não optante).
    /// </summary>
    public bool OptanteSimplesNacional { get; set; }

    /// <summary>
    /// Regime especial de tributação (<c>regEspTrib</c>). Ignorado quando
    /// optante pelo Simples Nacional (emitido como 0).
    /// </summary>
    public int RegimeEspecialTributacao { get; set; }
}
