using TaskFlow.Application;
using TaskFlow.Infrastructure;

namespace TaskFlow.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddTaskFlowDI(this IServiceCollection services)
        {
            services.AddApplicationDI();
            services.AddInfrastructureDI();

            return services;
        }

    }
}
