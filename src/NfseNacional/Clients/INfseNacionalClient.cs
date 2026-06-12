using NfseNacional.Common;
using NfseNacional.Requests;
using NfseNacional.Responses;

namespace NfseNacional.Clients;

/// <summary>Fachada principal da biblioteca (PRD §9.2).</summary>
public interface INfseNacionalClient
{
    Task<NfseResult<EmitirNfseResponse>> EmitirAsync(EmitirNfseRequest request, CancellationToken cancellationToken = default);

    Task<NfseResult<ConsultarNfseResponse>> ConsultarAsync(ConsultarNfseRequest request, CancellationToken cancellationToken = default);

    Task<NfseResult<CancelarNfseResponse>> CancelarAsync(CancelarNfseRequest request, CancellationToken cancellationToken = default);

    Task<NfseResult<ObterDocumentoResponse>> ObterDocumentoAsync(ObterDocumentoRequest request, CancellationToken cancellationToken = default);
}
