using NfseNacional.Common;

namespace NfseNacional.Validation;

/// <summary>Resultado de validação local (PRD RF-005).</summary>
public sealed class ValidationResult
{
    private readonly List<NfseErro> _errors = new();

    public bool IsValid => _errors.Count == 0;

    public IReadOnlyList<NfseErro> Errors => _errors;

    public void Add(string codigo, string mensagem) => _errors.Add(new NfseErro(codigo, mensagem));

    internal void AddIf(bool condicao, string codigo, string mensagem)
    {
        if (condicao)
            Add(codigo, mensagem);
    }
}
