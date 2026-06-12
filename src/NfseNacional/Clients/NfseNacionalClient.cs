using System.Xml;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NfseNacional.Certificates;
using NfseNacional.Clients.Dtos;
using NfseNacional.Common;
using NfseNacional.Configuration;
using NfseNacional.Requests;
using NfseNacional.Responses;
using NfseNacional.Validation;
using NfseNacional.Xml;

namespace NfseNacional.Clients;

/// <summary>
/// Implementação da fachada: orquestra validação → montagem do XML →
/// assinatura → compressão → comunicação HTTP → mapeamento padronizado.
/// </summary>
public sealed class NfseNacionalClient : INfseNacionalClient
{
    // Códigos tratados como "já cancelada" (sucesso) no cancelamento.
    private static readonly HashSet<string> CodigosJaCancelada = new(StringComparer.OrdinalIgnoreCase)
    {
        "135", "573", "E0840"
    };

    private readonly NfseNacionalHttpClient _http;
    private readonly ICertificadoDigitalProvider _certProvider;
    private readonly INfseValidator _validator;
    private readonly NfseNacionalOptions _options;
    private readonly ILogger<NfseNacionalClient> _logger;

    public NfseNacionalClient(
        NfseNacionalHttpClient http,
        ICertificadoDigitalProvider certProvider,
        INfseValidator validator,
        IOptions<NfseNacionalOptions> options,
        ILogger<NfseNacionalClient> logger)
    {
        _http = http;
        _certProvider = certProvider;
        _validator = validator;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<NfseResult<EmitirNfseResponse>> EmitirAsync(EmitirNfseRequest request, CancellationToken cancellationToken = default)
    {
        AplicarPadroes(request);

        var validacao = _validator.Validar(request);
        if (!validacao.IsValid)
            return NfseResult<EmitirNfseResponse>.Falha(validacao.Errors, "VALIDACAO", "Falha de validação local.");

        var dps = DpsXmlBuilder.Build(request, _options);

        // Idempotência: se a DPS já consta no ambiente nacional, retorna a
        // NFS-e existente em vez de reenviar.
        var existente = await _http.ConsultarDpsAsync(dps.IdDps, cancellationToken).ConfigureAwait(false);
        if (existente.Sucesso && existente.Dto is { } dpsDto
            && !dpsDto.PossuiErros && !string.IsNullOrWhiteSpace(dpsDto.ChaveAcesso))
        {
            _logger.LogInformation("DPS já recebida pelo ambiente nacional; retornando NFS-e existente.");
            var consultaExistente = await _http.ConsultarNfseAsync(dpsDto.ChaveAcesso!, cancellationToken).ConfigureAwait(false);
            var nfseExistenteXml = Descomprimir(consultaExistente.Dto?.NfseXmlGZipB64 ?? dpsDto.NfseXmlGZipB64);
            return NfseResult<EmitirNfseResponse>.Ok(
                MontarRespostaEmissao(dpsDto.ChaveAcesso!, dpsDto.IdDps ?? dps.IdDps, xmlEnviado: null, nfseExistenteXml),
                "JA_EMITIDA",
                "DPS já havia sido emitida.");
        }

        var cert = _certProvider.ObterCertificado();
        var doc = XmlSigner.Sign(dps.Xml, cert, dps.IdDps);
        var xmlAssinado = doc.OuterXml;
        var gzip = GzipBase64.Compress(xmlAssinado);

        var retorno = await _http.EmitirAsync(gzip, cancellationToken).ConfigureAwait(false);
        var dto = retorno.Dto;

        if (dto is not null && !dto.PossuiErros && !string.IsNullOrWhiteSpace(dto.ChaveAcesso))
        {
            var nfseXml = Descomprimir(dto.NfseXmlGZipB64);
            return NfseResult<EmitirNfseResponse>.Ok(
                MontarRespostaEmissao(dto.ChaveAcesso!, dto.IdDps ?? dps.IdDps, xmlAssinado, nfseXml),
                "SUCESSO",
                "NFS-e emitida.");
        }

        return NfseResult<EmitirNfseResponse>.Falha(MapearErros(dto?.Erros), CodigoStatus(retorno.StatusCode), "Falha na emissão.");
    }

    private static EmitirNfseResponse MontarRespostaEmissao(string chaveAcesso, string idDps, string? xmlEnviado, string? nfseXml)
    {
        var docNfse = NfseXmlReader.Parse(nfseXml);
        return new EmitirNfseResponse
        {
            ChaveAcesso = chaveAcesso,
            IdDps = idDps,
            Numero = NfseXmlReader.Valor(docNfse, "nNFSe", "nNFS-e"),
            CodigoVerificacao = NfseXmlReader.Valor(docNfse, "cDV", "codVerificacao"),
            XmlEnviado = xmlEnviado,
            XmlRetorno = nfseXml
        };
    }

    /// <summary>
    /// Preenche campos vazios do request com os padrões configurados em
    /// <see cref="NfseNacionalOptions"/> (CNPJ e município do prestador).
    /// </summary>
    private void AplicarPadroes(EmitirNfseRequest? request)
    {
        var prestador = request?.Prestador;
        if (prestador is null)
            return;

        if (string.IsNullOrWhiteSpace(prestador.Cnpj) && !string.IsNullOrWhiteSpace(_options.CnpjPrestador))
            prestador.Cnpj = _options.CnpjPrestador;
        if (string.IsNullOrWhiteSpace(prestador.CodigoMunicipio) && !string.IsNullOrWhiteSpace(_options.CodigoMunicipio))
            prestador.CodigoMunicipio = _options.CodigoMunicipio;
    }

    public async Task<NfseResult<ConsultarNfseResponse>> ConsultarAsync(ConsultarNfseRequest request, CancellationToken cancellationToken = default)
    {
        if (request is null || (string.IsNullOrWhiteSpace(request.ChaveAcesso) && string.IsNullOrWhiteSpace(request.IdDps)))
            return NfseResult<ConsultarNfseResponse>.Falha("VALIDACAO", "Informe ChaveAcesso ou IdDps.");

        var retorno = !string.IsNullOrWhiteSpace(request.ChaveAcesso)
            ? await _http.ConsultarNfseAsync(XmlSanitizer.SomenteDigitos(request.ChaveAcesso), cancellationToken).ConfigureAwait(false)
            : await _http.ConsultarDpsAsync(request.IdDps!, cancellationToken).ConfigureAwait(false);

        if (retorno.NaoEncontrado)
            return NfseResult<ConsultarNfseResponse>.Ok(new ConsultarNfseResponse { Encontrada = false }, "NAO_ENCONTRADA");

        var dto = retorno.Dto;
        if (dto is not null && !dto.PossuiErros && !string.IsNullOrWhiteSpace(dto.ChaveAcesso))
        {
            var nfseXml = Descomprimir(dto.NfseXmlGZipB64);
            var resposta = new ConsultarNfseResponse
            {
                Encontrada = true,
                ChaveAcesso = dto.ChaveAcesso,
                Numero = NfseXmlReader.Valor(nfseXml, "nNFSe", "nNFS-e"),
                XmlRetorno = nfseXml
            };
            return NfseResult<ConsultarNfseResponse>.Ok(resposta, "SUCESSO");
        }

        return NfseResult<ConsultarNfseResponse>.Falha(MapearErros(dto?.Erros), CodigoStatus(retorno.StatusCode), "Falha na consulta.");
    }

    public async Task<NfseResult<CancelarNfseResponse>> CancelarAsync(CancelarNfseRequest request, CancellationToken cancellationToken = default)
    {
        var validacao = _validator.Validar(request);
        if (!validacao.IsValid)
            return NfseResult<CancelarNfseResponse>.Falha(validacao.Errors, "VALIDACAO", "Falha de validação local.");

        var cnpjAutor = string.IsNullOrWhiteSpace(request.CnpjAutor) ? _options.CnpjPrestador : request.CnpjAutor!;
        var cert = _certProvider.ObterCertificado();
        var evento = PedRegEventoXmlBuilder.Build(request, _options, cnpjAutor);
        var doc = XmlSigner.Sign(evento.Xml, cert, evento.IdPedReg);
        var xmlAssinado = doc.OuterXml;
        var gzip = GzipBase64.Compress(xmlAssinado);

        var chave = XmlSanitizer.SomenteDigitos(request.ChaveAcesso);
        var retorno = await _http.EnviarEventoAsync(chave, gzip, cancellationToken).ConfigureAwait(false);
        var dto = retorno.Dto;
        var eventoXml = Descomprimir(dto?.EventoXmlGZipB64);
        var erros = dto?.TodosErros ?? Array.Empty<ErroDto>();

        var jaCancelada = erros.Any(e => e.Codigo is not null && CodigosJaCancelada.Contains(e.Codigo));

        if (retorno.Sucesso && erros.Count == 0 || jaCancelada)
        {
            var resposta = new CancelarNfseResponse
            {
                NumeroProtocolo = NfseXmlReader.Valor(eventoXml, "nProt", "nProtocolo"),
                JaCancelada = jaCancelada,
                XmlEnviado = xmlAssinado,
                XmlRetorno = eventoXml
            };
            return NfseResult<CancelarNfseResponse>.Ok(resposta, jaCancelada ? "JA_CANCELADA" : "SUCESSO", "Cancelamento processado.");
        }

        return NfseResult<CancelarNfseResponse>.Falha(MapearErros(erros), CodigoStatus(retorno.StatusCode), "Falha no cancelamento.");
    }

    public async Task<NfseResult<ObterDocumentoResponse>> ObterDocumentoAsync(ObterDocumentoRequest request, CancellationToken cancellationToken = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.ChaveAcesso))
            return NfseResult<ObterDocumentoResponse>.Falha("VALIDACAO", "ChaveAcesso é obrigatória.");

        var chave = XmlSanitizer.SomenteDigitos(request.ChaveAcesso);
        var retorno = await _http.ConsultarNfseAsync(chave, cancellationToken).ConfigureAwait(false);

        if (retorno.NaoEncontrado)
            return NfseResult<ObterDocumentoResponse>.Falha("NAO_ENCONTRADA", "NFS-e não encontrada.");

        var dto = retorno.Dto;
        if (dto is not null && !dto.PossuiErros && !string.IsNullOrWhiteSpace(dto.NfseXmlGZipB64))
        {
            var resposta = new ObterDocumentoResponse
            {
                ChaveAcesso = dto.ChaveAcesso ?? chave,
                Xml = Descomprimir(dto.NfseXmlGZipB64)
            };
            return NfseResult<ObterDocumentoResponse>.Ok(resposta, "SUCESSO");
        }

        return NfseResult<ObterDocumentoResponse>.Falha(MapearErros(dto?.Erros), CodigoStatus(retorno.StatusCode), "Documento indisponível.");
    }

    private string? Descomprimir(string? gzipB64)
    {
        if (string.IsNullOrWhiteSpace(gzipB64))
            return null;
        try
        {
            return GzipBase64.Decompress(gzipB64!);
        }
        catch (Exception ex) when (ex is FormatException or InvalidDataException)
        {
            _logger.LogWarning("Falha ao descomprimir XML de retorno.");
            return null;
        }
    }

    private static IReadOnlyList<NfseErro> MapearErros(IReadOnlyCollection<ErroDto>? erros)
    {
        if (erros is null || erros.Count == 0)
            return new[] { new NfseErro("DESCONHECIDO", "Erro não detalhado pela NFS-e Nacional.") };

        return erros
            .Select(e => new NfseErro(
                e.Codigo ?? "DESCONHECIDO",
                e.Descricao ?? e.Mensagem ?? "Erro não detalhado.",
                e.Complemento))
            .ToList();
    }

    private static string CodigoStatus(System.Net.HttpStatusCode status) => ((int)status).ToString();
}
