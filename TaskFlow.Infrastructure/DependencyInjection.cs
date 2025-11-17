using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Domain.Interfaces;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Infrastructure.Repositories;

namespace TaskFlow.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(option => {

                option.UseSqlServer("Data Source=.;Initial Catalog=TaskFlowDB;User ID=sa;Password=123456789;Encrypt=False;Trust Server Certificate=True",
                    sqlServerOptions => sqlServerOptions.UseNetTopologySuite());

            });

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IFacilityRepository, FacilityRepository>();
            services.AddScoped<IAssetRepository, AssetRepository>();

            return services;
        }
    }
}
