namespace NfseNacional.Configuration;

/// <summary>
/// Ambiente da NFS-e Nacional. Deve ser informado explicitamente (RN-002) para
/// evitar emissão acidental em produção.
/// </summary>
public enum AmbienteNfse
{
    /// <summary>Ambiente de testes. <c>tpAmb = 2</c>.</summary>
    Homologacao = 2,

    /// <summary>Ambiente real de emissão. <c>tpAmb = 1</c>.</summary>
    Producao = 1
}
