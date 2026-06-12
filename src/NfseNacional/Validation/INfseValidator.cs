using NfseNacional.Requests;

namespace NfseNacional.Validation;

/// <summary>Valida localmente os requests antes do envio (PRD RF-005).</summary>
public interface INfseValidator
{
    ValidationResult Validar(EmitirNfseRequest request);
    ValidationResult Validar(CancelarNfseRequest request);
}
