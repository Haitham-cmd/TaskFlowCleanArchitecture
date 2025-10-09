using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(option => { 
            
                option.UseSqlServer("Server=localhost,1433;Database=TaskFlowDb;User Id=sa;Password=Your_password123;");

            });
          
            return services;
        }
    }
}
