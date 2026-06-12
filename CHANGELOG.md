# Changelog

Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/);
versionamento [SemVer](https://semver.org/lang/pt-BR/).

## [Não lançado]

### Corrigido (code review)
- `tpRetISSQN` invertido (emitia 1=não retido para ISS retido).
- `pAliq`: agora em fração (0.02 = 2%) e somente quando há retenção, como em produção.
- `regApTribSN` incluído no `regTrib` (faltava no XSD sequence).
- Assinatura XML: RSA-SHA256 (default .NET) em vez de SHA1 forçado; RSA disposto após assinar.
- `totTrib`: emite `pTotTribSN` (configurável via `PercentualTotalTributosSN`).
- Regime tributário configurável: `Prestador.OptanteSimplesNacional` e `RegimeEspecialTributacao`.
- Prestador pessoa física: `tpInsc` calculado (CPF/CNPJ) e elemento `<CPF>` suportado.
- Idempotência de emissão: consulta DPS por `idDps` antes de reenviar (`JA_EMITIDA`).
- Logs: chave de acesso e `idDps` mascarados de fato.
- API morta removida: `EmitirNfseRequest.Valores`/`ValoresNfse`, `Endereco.Uf/Complemento`; `NfseNacionalOptions.CnpjPrestador/CodigoMunicipio` agora funcionam como defaults do request.

### Adicionado
- Estrutura base do pacote (`net8.0`, `net9.0`, `netstandard2.1`).
- Configuração via `AddNfseNacional` com `NfseNacionalOptions`.
- Certificado digital A1 (`CertificadoDigital.FromPfx`).
- Emissão de NFS-e (DPS assinada, gzip+base64, mTLS).
- Consulta por chave de acesso e por `idDps`.
- Cancelamento via evento `e101101` (tratamento de "já cancelada").
- Obtenção do documento (XML) da NFS-e.
- Validação local (CNPJ/CPF, IBGE, campos obrigatórios).
- Resultado padronizado `NfseResult<T>` e exceções tipadas.
- Testes unitários e de integração (WireMock).
