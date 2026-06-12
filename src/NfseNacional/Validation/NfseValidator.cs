using NfseNacional.Requests;
using NfseNacional.Xml;

namespace NfseNacional.Validation;

/// <summary>Validador local zero-dependency dos dados fiscais.</summary>
public sealed class NfseValidator : INfseValidator
{
    public ValidationResult Validar(EmitirNfseRequest request)
    {
        var r = new ValidationResult();
        if (request is null)
        {
            r.Add("NFSE-VAL-000", "Request de emissão nulo.");
            return r;
        }

        r.AddIf(request.NumeroDps <= 0, "NFSE-VAL-001", "NumeroDps deve ser maior que zero.");

        var p = request.Prestador;
        r.AddIf(p is null, "NFSE-VAL-010", "Prestador é obrigatório.");
        if (p is not null)
        {
            r.AddIf(!DocumentoFiscalValidator.CpfOuCnpjValido(p.Cnpj), "NFSE-VAL-011", "CNPJ/CPF do prestador inválido.");
            r.AddIf(!DocumentoFiscalValidator.IbgeValido(p.CodigoMunicipio), "NFSE-VAL-012", "Código IBGE do prestador inválido.");
            r.AddIf(string.IsNullOrWhiteSpace(p.RazaoSocial), "NFSE-VAL-013", "Razão social do prestador é obrigatória.");
        }

        var s = request.Servico;
        r.AddIf(s is null, "NFSE-VAL-020", "Serviço é obrigatório.");
        if (s is not null)
        {
            r.AddIf(string.IsNullOrWhiteSpace(s.CodigoServico), "NFSE-VAL-021", "Código do serviço é obrigatório.");
            r.AddIf(string.IsNullOrWhiteSpace(s.Discriminacao), "NFSE-VAL-022", "Discriminação do serviço é obrigatória.");
            r.AddIf(s.ValorServico <= 0, "NFSE-VAL-023", "Valor do serviço deve ser maior que zero.");
            r.AddIf(s.AliquotaIss is < 0 or > 1, "NFSE-VAL-024", "Alíquota do ISS deve estar entre 0 e 1 (ex.: 0.02 = 2%).");
            r.AddIf(!string.IsNullOrWhiteSpace(s.CodigoMunicipioPrestacao)
                    && !DocumentoFiscalValidator.IbgeValido(s.CodigoMunicipioPrestacao),
                "NFSE-VAL-025", "Código IBGE do município de prestação inválido.");
        }

        var t = request.Tomador;
        if (t is not null)
        {
            r.AddIf(!string.IsNullOrWhiteSpace(t.CpfCnpj) && !DocumentoFiscalValidator.CpfOuCnpjValido(t.CpfCnpj),
                "NFSE-VAL-030", "CPF/CNPJ do tomador inválido.");
            r.AddIf(!string.IsNullOrWhiteSpace(t.Email) && !XmlSanitizer.EmailValido(t.Email),
                "NFSE-VAL-031", "E-mail do tomador inválido.");
        }

        return r;
    }

    public ValidationResult Validar(CancelarNfseRequest request)
    {
        var r = new ValidationResult();
        if (request is null)
        {
            r.Add("NFSE-VAL-100", "Request de cancelamento nulo.");
            return r;
        }

        var chave = XmlSanitizer.SomenteDigitos(request.ChaveAcesso);
        r.AddIf(chave.Length != 50, "NFSE-VAL-101", "Chave de acesso deve ter 50 dígitos.");
        r.AddIf(string.IsNullOrWhiteSpace(request.Justificativa) || request.Justificativa.Trim().Length < 15,
            "NFSE-VAL-102", "Justificativa deve ter ao menos 15 caracteres.");
        return r;
    }
}
