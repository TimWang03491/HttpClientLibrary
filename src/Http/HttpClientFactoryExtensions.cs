using Microsoft.Extensions.DependencyInjection;

namespace HttpClientLibrary.Http
{
    public static class HttpClientFactoryExtensions
    {
        /// <summary>
        /// 註冊 IHttpService / HttpService typed client。
        /// </summary>
        /// <param name="services">DI 服務集合</param>
        /// <param name="configure">可選：設定 BaseAddress、Timeout、Handler 等</param>
        public static IHttpClientBuilder AddCommonHttpClient(
            this IServiceCollection services,
            Action<IHttpClientBuilder>? configure = null)
        {
            var builder = services.AddHttpClient<IHttpService, HttpService>();
            configure?.Invoke(builder);
            return builder;
        }
    }
}
