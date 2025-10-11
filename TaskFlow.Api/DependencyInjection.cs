using TaskFlow.Application;
using TaskFlow.Infrastructure;

namespace TaskFlow.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services)
        {
            services.AddApplicationDI().
                AddInfrastructureDI();


            return services;
        }
    }
}
