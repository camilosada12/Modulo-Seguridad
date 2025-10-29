using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Context
{
    public static class DbContextFactory
    {
        public static void AddApplicationDbContextFactory(this IServiceCollection services, IConfiguration configuration)
        {
            var provider = configuration["DB_PROVIDER"]?.ToLower();

            switch (provider)
            {
                case "mysql":
                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseMySql(configuration.GetConnectionString("MySqlConnection"),
                        ServerVersion.AutoDetect(configuration.GetConnectionString("MySqlConnection"))
                        ));
                    break;

                case "postgres":
                case "postgresql":
                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseNpgsql(configuration.GetConnectionString("PostgreConnection")));
                    break;

                default:
                    services.AddDbContext<ApplicationDbContext>(options =>
                        options.UseSqlServer(configuration.GetConnectionString("SqlServerConnection")));
                    break;
            }
        }
    }
}
