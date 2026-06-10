using Insurance.Client.Middleware;
using Refit;

namespace Insurance.Client.Http;

public static class DependencyInjection
{
    private static readonly string baseAddress = $"{StringProvider.ApiAddress}/api";

    public static IServiceCollection AddHttpLayer(this IServiceCollection services)
    {
        services.AddTransient<OIDCTokenHandler>();

        services.AddRefitClient<IBrokerRestService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
            .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IClaimRestService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
            .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IClientRestService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
            .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IDocumentRestService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
            .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IInsuranceRestService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
            .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IInternalRestService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
            .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<IPolicyRestService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
            .AddHttpMessageHandler<OIDCTokenHandler>();

        services.AddRefitClient<ITempRestService>(new RefitSettings()
        {
            ContentSerializer = new NewtonsoftJsonContentSerializer()
        })
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseAddress))
        .AddHttpMessageHandler<OIDCTokenHandler>();

        return services;
    }
}
