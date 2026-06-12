# NfseNacional.Sample.Console

Exemplo de uso do pacote `NfseNacional` via aplicação console. Demonstra emissão de NFS-e no ambiente de **homologação** do SEFIN Nacional.

## Pré-requisitos

- .NET 8 SDK
- Certificado digital A1 (`.pfx`) válido para o CNPJ prestador
- Acesso à internet (endpoint `https://sefin.producaorestrita.nfse.gov.br`)

## Configuração

Defina as variáveis de ambiente antes de executar:

```bash
export NFSE_CERT_PATH="/caminho/para/certificado.pfx"
export NFSE_CERT_SENHA="senha-do-pfx"
```

No Windows (PowerShell):

```powershell
$env:NFSE_CERT_PATH = "C:\certs\certificado.pfx"
$env:NFSE_CERT_SENHA = "senha-do-pfx"
```

## Executar

A partir da raiz da solução:

```bash
dotnet run --project samples/NfseNacional.Sample.Console
```

Ou direto na pasta do projeto:

```bash
cd samples/NfseNacional.Sample.Console
dotnet run
```

## O que o exemplo faz

1. Lê certificado A1 via `CertificadoDigital.FromPfx`.
2. Registra `INfseNacionalClient` com `AddNfseNacional` apontando para homologação.
3. Emite NFS-e com:
   - Prestador: CNPJ `12345678000199`, município `3106200` (Belo Horizonte).
   - Tomador: CPF `52998224725`.
   - Serviço: código `0107`, valor R$ 1.500,00, alíquota ISS 2% (sem retenção).
4. Imprime chave de acesso e número da nota ou lista de erros.

## Adaptando para seu uso

Altere em `Program.cs`:

| Campo | Onde |
|---|---|
| CNPJ prestador | `o.CnpjPrestador` e `Prestador.Cnpj` |
| Município (IBGE 7 dígitos) | `o.CodigoMunicipio` e `Prestador.CodigoMunicipio` |
| Inscrição municipal | `Prestador.InscricaoMunicipal` (obrigatório em produção) |
| Dados do tomador | `Tomador` (CPF ou CNPJ, nome, e-mail) |
| Código de serviço LC 116 | `Servico.CodigoServico` |
| Alíquota ISS | `Servico.AliquotaIss` — fração, ex: `0.02` = 2% |
| Ambiente | `o.Ambiente = AmbienteNfse.Producao` para produção |

> **Atenção:** `AliquotaIss` é uma fração, não percentual. 2% = `0.02m`, não `2.00m`.

## Logs

O exemplo configura `AddSimpleConsole` com nível `Information`. Para ver detalhes HTTP (URL mascarada, tempo de resposta):

```csharp
.SetMinimumLevel(LogLevel.Debug)
```

Senhas e bytes do certificado **nunca** aparecem nos logs.
