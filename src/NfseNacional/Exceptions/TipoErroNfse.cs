namespace NfseNacional.Exceptions;

/// <summary>Categorias padronizadas de erro (PRD RF-006).</summary>
public enum TipoErroNfse
{
    Desconhecido = 0,
    ValidacaoLocal = 1,
    Autenticacao = 2,
    Certificado = 3,
    Http = 4,
    RetornoNfse = 5,
    Serializacao = 6,
    Timeout = 7,
    ServicoIndisponivel = 8
}
