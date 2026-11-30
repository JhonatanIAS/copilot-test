using Microsoft.Extensions.DependencyInjection;

namespace testdic.Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services)
        {
            services.AddScoped<ICityWeatherBusiness, CityWeatherBusiness>();
            return services;
        }
    }
}
