namespace NfseNacional.Common;

/// <summary>
/// Resultado padronizado de uma operação da NFS-e Nacional. Erros de negócio
/// não lançam exceção: são reportados em <see cref="Erros"/> com
/// <see cref="Sucesso"/> em <c>false</c>.
/// </summary>
/// <typeparam name="T">Tipo dos dados retornados em caso de sucesso.</typeparam>
public sealed class NfseResult<T>
{
    private NfseResult(bool sucesso, T? dados, string? codigo, string? mensagem, IReadOnlyList<NfseErro> erros)
    {
        Sucesso = sucesso;
        Dados = dados;
        Codigo = codigo;
        Mensagem = mensagem;
        Erros = erros;
    }

    /// <summary>Indica se a operação foi bem-sucedida.</summary>
    public bool Sucesso { get; }

    /// <summary>Código de status da operação, quando disponível.</summary>
    public string? Codigo { get; }

    /// <summary>Mensagem resumo da operação.</summary>
    public string? Mensagem { get; }

    /// <summary>Dados retornados em caso de sucesso.</summary>
    public T? Dados { get; }

    /// <summary>Erros ou alertas associados à operação.</summary>
    public IReadOnlyList<NfseErro> Erros { get; }

    public static NfseResult<T> Ok(T dados, string? codigo = null, string? mensagem = null) =>
        new(true, dados, codigo, mensagem, Array.Empty<NfseErro>());

    public static NfseResult<T> Falha(IReadOnlyList<NfseErro> erros, string? codigo = null, string? mensagem = null) =>
        new(false, default, codigo, mensagem, erros);

    public static NfseResult<T> Falha(string codigo, string mensagem) =>
        new(false, default, codigo, mensagem, new[] { new NfseErro(codigo, mensagem) });
}
