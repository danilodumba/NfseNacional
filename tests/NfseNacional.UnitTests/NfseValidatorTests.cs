using FluentAssertions;
using NfseNacional.Models;
using NfseNacional.Requests;
using NfseNacional.Validation;
using Xunit;

namespace NfseNacional.UnitTests;

public class NfseValidatorTests
{
    private readonly NfseValidator _validator = new();

    [Fact]
    public void Emitir_RequestValido_PassaValidacao()
    {
        var req = new EmitirNfseRequest
        {
            NumeroDps = 1,
            Prestador = new Prestador { Cnpj = "11444777000161", CodigoMunicipio = "3106200", RazaoSocial = "X" },
            Servico = new Servico { CodigoServico = "0107", Discriminacao = "Y", ValorServico = 10m }
        };

        _validator.Validar(req).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Emitir_CnpjInvalido_Falha()
    {
        var req = new EmitirNfseRequest
        {
            NumeroDps = 1,
            Prestador = new Prestador { Cnpj = "123", CodigoMunicipio = "3106200", RazaoSocial = "X" },
            Servico = new Servico { CodigoServico = "0107", Discriminacao = "Y", ValorServico = 10m }
        };

        var r = _validator.Validar(req);
        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.Codigo == "NFSE-VAL-011");
    }

    [Fact]
    public void Cancelar_JustificativaCurta_Falha()
    {
        var req = new CancelarNfseRequest
        {
            ChaveAcesso = new string('1', 50),
            Justificativa = "curta"
        };

        var r = _validator.Validar(req);
        r.IsValid.Should().BeFalse();
        r.Errors.Should().Contain(e => e.Codigo == "NFSE-VAL-102");
    }
}
