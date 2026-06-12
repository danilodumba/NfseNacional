# NfseNacional

Biblioteca .NET para integração com a **NFS-e Nacional** (ADN / SEFIN): emissão, consulta, cancelamento e obtenção de documentos de notas fiscais de serviço usando certificado digital A1.

[![NuGet](https://img.shields.io/nuget/v/NfseNacional)](https://www.nuget.org/packages/NfseNacional)
[![.NET](https://img.shields.io/badge/.NET-net8%20%7C%20net9%20%7C%20netstandard2.1-blue)](https://dotnet.microsoft.com)
[![Licença](https://img.shields.io/badge/licença-MIT-green)](LICENSE)

## Instalação

```bash
dotnet add package NfseNacional
```

## Início rápido

```csharp
// Program.cs / Startup
services.AddNfseNacional(o =>
{
    o.Ambiente         = AmbienteNfse.Homologacao;   // ou Producao
    o.CnpjPrestador    = "12345678000199";
    o.CodigoMunicipio  = "3106200";                  // código IBGE 7 dígitos
    o.Certificado      = CertificadoDigital.FromPfx("/path/cert.pfx", "senha");
});

// Injetado onde precisar
public class MeuServico(INfseNacionalClient nfse) { ... }
```

### Emitir NFS-e

```csharp
var resultado = await nfse.EmitirAsync(new EmitirNfseRequest
{
    NumeroDps = 1,
    Prestador = new Prestador
    {
        Cnpj              = "12345678000199",
        CodigoMunicipio   = "3106200",
        RazaoSocial       = "Empresa Exemplo Ltda",
        InscricaoMunicipal = "123456",           // obrigatória em produção
    },
    Tomador = new Tomador
    {
        CpfCnpj    = "52998224725",
        RazaoSocial = "Cliente Exemplo",
        Email      = "cliente@exemplo.com.br",
    },
    Servico = new Servico
    {
        CodigoServico            = "0107",
        Discriminacao            = "Desenvolvimento de software sob encomenda",
        CodigoMunicipioPrestacao = "3106200",
        ValorServico             = 1500.00m,
        AliquotaIss              = 0.02m,       // fração: 0.02 = 2%
        IssRetido                = false,
    }
});

if (resultado.Sucesso)
    Console.WriteLine($"Chave: {resultado.Dados!.ChaveAcesso} | Número: {resultado.Dados.Numero}");
else
    foreach (var erro in resultado.Erros)
        Console.WriteLine($"[{erro.Codigo}] {erro.Descricao}");
```

> **Idempotência:** se a DPS já foi enviada anteriormente, `EmitirAsync` detecta pelo `idDps` e retorna `resultado.Codigo == "JA_EMITIDA"` sem reenviar.

### Consultar NFS-e

```csharp
// Por chave de acesso (50 chars)
var r = await nfse.ConsultarAsync(new ConsultarNfseRequest { ChaveAcesso = chave });

// Por idDps
var r = await nfse.ConsultarAsync(new ConsultarNfseRequest { IdDps = idDps });

if (r.Sucesso && r.Dados!.Encontrada)
    Console.WriteLine(r.Dados.XmlNfse);
```

### Cancelar NFS-e

```csharp
var r = await nfse.CancelarAsync(new CancelarNfseRequest
{
    ChaveAcesso  = chave,
    Justificativa = "Erro na emissão da nota fiscal",
    Motivo       = MotivoCancelamento.ErroNaEmissao,
});

if (r.Sucesso)
    Console.WriteLine(r.Dados!.JaCancelada ? "Já estava cancelada." : $"Protocolo: {r.Dados.NumeroProtocolo}");
```

### Obter documento XML

```csharp
var r = await nfse.ObterDocumentoAsync(new ObterDocumentoRequest { ChaveAcesso = chave });

if (r.Sucesso)
    Console.WriteLine(r.Dados!.XmlNfse);
```

## Tratamento de erros

Operações **nunca lançam exceção** para erros de negócio — usam `NfseResult<T>`:

| Propriedade | Tipo | Descrição |
|---|---|---|
| `Sucesso` | `bool` | `true` se a operação foi bem-sucedida |
| `Dados` | `T?` | Dados da resposta (quando `Sucesso == true`) |
| `Erros` | `IReadOnlyList<NfseErro>` | Lista de erros/alertas do SEFIN |
| `Codigo` | `string?` | Código de status (ex.: `"JA_EMITIDA"`, `"JA_CANCELADA"`) |

Exceções são lançadas apenas em falhas técnicas duras (`NfseNacionalException`):

```csharp
try
{
    var r = await nfse.EmitirAsync(request);
}
catch (CertificadoException ex)
{
    // Certificado inválido, expirado ou sem chave privada
}
catch (NfseNacionalException ex) when (ex.Tipo == TipoErroNfse.Timeout)
{
    // Timeout de rede
}
```

## Certificado digital

```csharp
// A partir de arquivo
var cert = CertificadoDigital.FromPfx("/caminho/cert.pfx", "senha");

// A partir de bytes (ex.: armazenado no banco ou Key Vault)
var cert = CertificadoDigital.FromPfx(pfxBytes, "senha");
```

O mesmo certificado é usado para **assinar o XML da DPS** (XML-DSig RSA-SHA256) e para a autenticação **mTLS** com o SEFIN.

## Configuração completa

```csharp
services.AddNfseNacional(o =>
{
    o.Ambiente                   = AmbienteNfse.Producao;
    o.CnpjPrestador              = "12345678000199";
    o.CodigoMunicipio            = "3106200";
    o.Certificado                = CertificadoDigital.FromPfx(pfxBytes, senha);
    o.Serie                      = "00900";          // série padrão da DPS
    o.PercentualTotalTributosSN  = 6.00m;            // pTotTribSN (Simples Nacional)
    o.Timeout                    = TimeSpan.FromSeconds(60);
    o.VersaoAplicativo           = "MeuSistema_1.0";
    // Sobrescreve URLs (útil para testes ou ambientes customizados):
    o.UrlProducao                = "https://sefin.nfse.gov.br";
    o.UrlHomologacao             = "https://sefin.producaorestrita.nfse.gov.br";
});
```

### Prestador optante pelo Simples Nacional

```csharp
Prestador = new Prestador
{
    // ...
    OptanteSimplesNacional    = true,
    RegimeEspecialTributacao  = 0,   // ignorado para optantes; emitido como 0
}
```

## Ambientes

| `AmbienteNfse` | Endpoint |
|---|---|
| `Homologacao` | `https://sefin.producaorestrita.nfse.gov.br` |
| `Producao` | `https://sefin.nfse.gov.br` |

> A inscrição municipal (`Prestador.InscricaoMunicipal`) é exigida pelo SEFIN apenas em produção.

## Alíquota ISS

`AliquotaIss` é uma **fração**, não percentual:

| Taxa | Valor correto |
|---|---|
| 2% | `0.02m` |
| 5% | `0.05m` |

Quando `IssRetido = false`, a alíquota não é enviada no XML (conforme especificação do SEFIN).

## Compatibilidade

| TFM | Observações |
|---|---|
| `net8.0` | Recomendado |
| `net9.0` | Suportado; usa `X509CertificateLoader` (SYSLIB0057) |
| `netstandard2.1` | Compatível com .NET Core 3.x e .NET 5+; sem `DateOnly` |

**Dependências obrigatórias:**
- `Microsoft.Extensions.DependencyInjection.Abstractions`
- `Microsoft.Extensions.Http`
- `Microsoft.Extensions.Logging.Abstractions`
- `System.Security.Cryptography.Xml`

## Compilar e testar

```bash
dotnet build                                    # todos os TFMs
dotnet test                                     # unit + integração
dotnet test tests/NfseNacional.UnitTests        # somente unitários
dotnet pack src/NfseNacional -c Release         # gera .nupkg
```

## Exemplo completo

Veja [`samples/NfseNacional.Sample.Console`](samples/NfseNacional.Sample.Console/README.md) para um exemplo funcional com variáveis de ambiente `NFSE_CERT_PATH` e `NFSE_CERT_SENHA`.

## Licença

[MIT](LICENSE) — Copyright © 2026 Danilo Dumba
