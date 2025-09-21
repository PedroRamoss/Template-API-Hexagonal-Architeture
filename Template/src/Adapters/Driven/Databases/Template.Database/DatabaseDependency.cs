using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Template.Database.Repositories;
using Template.Domain.Repositories;

namespace Template.Database
{
    public static class DatabaseDependency
    {
        public static void AddDatabaseDependency(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IDbConnection>(connection =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                return new SqlConnection(connectionString);
            });

            services.AddScoped<IMedicoRepostory, MedicoRepostory>();
        }
    }
}
