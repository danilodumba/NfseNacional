namespace NfseNacional.Models;

/// <summary>Dados do serviço prestado.</summary>
public sealed class Servico
{
    /// <summary>Código de tributação nacional (item da lista de serviços / cTribNac).</summary>
    public string CodigoServico { get; set; } = string.Empty;

    /// <summary>Descrição/discriminação do serviço.</summary>
    public string Discriminacao { get; set; } = string.Empty;

    /// <summary>Código IBGE (7 dígitos) do município de prestação.</summary>
    public string CodigoMunicipioPrestacao { get; set; } = string.Empty;

    /// <summary>Valor do serviço.</summary>
    public decimal ValorServico { get; set; }

    /// <summary>Alíquota do ISS (ex.: 0.02 = 2%).</summary>
    public decimal? AliquotaIss { get; set; }

    /// <summary>Indica se o ISS é retido pelo tomador.</summary>
    public bool IssRetido { get; set; }
}
