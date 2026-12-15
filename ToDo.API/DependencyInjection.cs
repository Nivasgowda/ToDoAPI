using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using Todo.Infrastructure.Persistence.Entities;

namespace ToDo.API
{
    public static class DependencyInjection
    {


        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            //connectionstring initialization 

            var connectionstrings = config.GetConnectionString("DatabaseConnection");

            services.AddDbContext<TodoAppDbContext>(options =>
            {
                options.UseSqlServer (connectionstrings);
            });

            return services;
        }
    }
}
