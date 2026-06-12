namespace NfseNacional.Common;

/// <summary>
/// Representa um erro ou alerta retornado por uma operação da NFS-e Nacional.
/// </summary>
public sealed record NfseErro
{
    public NfseErro(string codigo, string mensagem, string? complemento = null)
    {
        Codigo = codigo;
        Mensagem = mensagem;
        Complemento = complemento;
    }

    /// <summary>Código do erro (ex.: <c>E0001</c>, <c>573</c>).</summary>
    public string Codigo { get; }

    /// <summary>Descrição/mensagem do erro.</summary>
    public string Mensagem { get; }

    /// <summary>Detalhe adicional, quando fornecido pelo serviço.</summary>
    public string? Complemento { get; }

    public override string ToString() =>
        string.IsNullOrEmpty(Complemento)
            ? $"{Codigo} - {Mensagem}"
            : $"{Codigo} - {Mensagem} ({Complemento})";
}
