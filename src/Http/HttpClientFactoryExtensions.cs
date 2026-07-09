using Microsoft.Extensions.DependencyInjection;

namespace HttpClientLibrary.Http
{
    public static class HttpClientFactoryExtensions
    {
        public static IServiceCollection AddCommonHttpClient(
            this IServiceCollection services)
        {
            services.AddHttpClient<IHttpService, HttpService>();

            return services;
        }
    }
}
