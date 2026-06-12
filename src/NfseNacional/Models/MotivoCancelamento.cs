namespace NfseNacional.Models;

/// <summary>Motivo do cancelamento da NFS-e (código <c>cMotivo</c> do evento).</summary>
public enum MotivoCancelamento
{
    /// <summary>Erro na emissão.</summary>
    ErroNaEmissao = 1,

    /// <summary>Serviço não prestado.</summary>
    ServicoNaoProcedido = 2,

    /// <summary>Duplicidade da nota.</summary>
    Duplicidade = 3,

    /// <summary>Outros.</summary>
    Outros = 9
}
