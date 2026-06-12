namespace NfseNacional.Models;

/// <summary>Dados do tomador do serviço.</summary>
public sealed class Tomador
{
    /// <summary>CPF ou CNPJ do tomador (somente dígitos ou formatado).</summary>
    public string? CpfCnpj { get; set; }

    public string? RazaoSocial { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public Endereco? Endereco { get; set; }
}
