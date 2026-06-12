using FluentAssertions;
using NfseNacional.Validation;
using Xunit;

namespace NfseNacional.UnitTests;

public class DocumentoFiscalValidatorTests
{
    [Theory]
    [InlineData("11444777000161", true)]
    [InlineData("11.444.777/0001-61", true)]
    [InlineData("11444777000160", false)]
    [InlineData("00000000000000", false)]
    [InlineData("123", false)]
    public void CnpjValido(string cnpj, bool esperado) =>
        DocumentoFiscalValidator.CnpjValido(cnpj).Should().Be(esperado);

    [Theory]
    [InlineData("52998224725", true)]
    [InlineData("529.982.247-25", true)]
    [InlineData("52998224724", false)]
    [InlineData("11111111111", false)]
    public void CpfValido(string cpf, bool esperado) =>
        DocumentoFiscalValidator.CpfValido(cpf).Should().Be(esperado);

    [Theory]
    [InlineData("3106200", true)]
    [InlineData("0000000", false)]
    [InlineData("31062", false)]
    public void IbgeValido(string codigo, bool esperado) =>
        DocumentoFiscalValidator.IbgeValido(codigo).Should().Be(esperado);
}
