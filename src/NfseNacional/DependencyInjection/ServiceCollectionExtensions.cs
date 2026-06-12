using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using NfseNacional.Certificates;
using NfseNacional.Clients;
using NfseNacional.Configuration;
using NfseNacional.Validation;

namespace NfseNacional.DependencyInjection;

/// <summary>Extensões de registro no contêiner de DI (PRD RF-008).</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra o cliente da NFS-e Nacional, o validador, o provedor de
    /// certificado e o <see cref="HttpClient"/> com mTLS.
    /// </summary>
    public static IServiceCollection AddNfseNacional(this IServiceCollection services, Action<NfseNacionalOptions> configure)
    {
        if (configure is null)
            throw new ArgumentNullException(nameof(configure));

        services.AddOptions<NfseNacionalOptions>()
            .Configure(configure)
            .Validate(o => o.Certificado is not null, "Certificado digital é obrigatório.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.CnpjPrestador), "CnpjPrestador é obrigatório.");

        services.AddSingleton<ICertificadoDigitalProvider, CertificadoDigitalProvider>();
        services.AddSingleton<INfseValidator, NfseValidator>();

        services.AddHttpClient<NfseNacionalHttpClient>(NfseNacionalHttpClient.HttpClientName)
            .ConfigurePrimaryHttpMessageHandler(sp =>
            {
                var cert = sp.GetRequiredService<ICertificadoDigitalProvider>().ObterCertificado();
                var handler = new HttpClientHandler
                {
                    ClientCertificateOptions = ClientCertificateOption.Manual
                };
                handler.ClientCertificates.Add(cert);
                return handler;
            });

        services.AddScoped<INfseNacionalClient, NfseNacionalClient>();
        return services;
    }
}
