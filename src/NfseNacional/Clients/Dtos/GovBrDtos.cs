using System.Text.Json.Serialization;

namespace NfseNacional.Clients.Dtos;

/// <summary>Corpo do POST de emissão de DPS.</summary>
internal sealed class EnviarDpsRequest
{
    [JsonPropertyName("dpsXmlGZipB64")]
    public string DpsXmlGZipB64 { get; set; } = string.Empty;
}

/// <summary>Corpo do POST de registro de evento (cancelamento).</summary>
internal sealed class EnviarEventoRequest
{
    [JsonPropertyName("pedidoRegistroEventoXmlGZipB64")]
    public string PedidoRegistroEventoXmlGZipB64 { get; set; } = string.Empty;
}

/// <summary>Erro/alerta retornado pelo serviço.</summary>
internal sealed class ErroDto
{
    [JsonPropertyName("codigo")] public string? Codigo { get; set; }
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("complemento")] public string? Complemento { get; set; }
    [JsonPropertyName("mensagem")] public string? Mensagem { get; set; }
}

/// <summary>Retorno de emissão/consulta de NFS-e.</summary>
internal sealed class RetornoDps
{
    [JsonPropertyName("tipoAmbiente")] public int? TipoAmbiente { get; set; }
    [JsonPropertyName("versaoAplicativo")] public string? VersaoAplicativo { get; set; }
    [JsonPropertyName("dataHoraProcessamento")] public DateTimeOffset? DataHoraProcessamento { get; set; }
    [JsonPropertyName("idDps")] public string? IdDps { get; set; }
    [JsonPropertyName("chaveAcesso")] public string? ChaveAcesso { get; set; }
    [JsonPropertyName("nfseXmlGZipB64")] public string? NfseXmlGZipB64 { get; set; }
    [JsonPropertyName("erros")] public List<ErroDto>? Erros { get; set; }
    [JsonPropertyName("alertas")] public List<ErroDto>? Alertas { get; set; }

    public bool PossuiErros => Erros is { Count: > 0 };
}

/// <summary>Retorno do registro de evento.</summary>
internal sealed class RetornoEvento
{
    [JsonPropertyName("tipoAmbiente")] public int? TipoAmbiente { get; set; }
    [JsonPropertyName("versaoAplicativo")] public string? VersaoAplicativo { get; set; }
    [JsonPropertyName("dataHoraProcessamento")] public DateTimeOffset? DataHoraProcessamento { get; set; }
    [JsonPropertyName("eventoXmlGZipB64")] public string? EventoXmlGZipB64 { get; set; }

    // O serviço alterna entre singular e plural; ambos mapeados.
    [JsonPropertyName("erros")] public List<ErroDto>? Erros { get; set; }
    [JsonPropertyName("erro")] public List<ErroDto>? Erro { get; set; }
    [JsonPropertyName("alertas")] public List<ErroDto>? Alertas { get; set; }
    [JsonPropertyName("alerta")] public List<ErroDto>? Alerta { get; set; }

    public IReadOnlyList<ErroDto> TodosErros =>
        (Erros ?? Enumerable.Empty<ErroDto>())
            .Concat(Erro ?? Enumerable.Empty<ErroDto>())
            .ToList();
}
