using Domain.Contracts;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Data;
using Persistence.Identity;
using Persistence.Repositories;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public static class InfrastructureServicesRegistration
    {

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,IConfiguration configuration)
        {
           services.AddDbContext<StoreDbContext>(options =>

            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            );
            services.AddDbContext<StoreIdentityDbContext>(options =>

           options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"))
           );

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped<ICacheRepository, CacheRepository>();
            services.AddScoped<IDbInitializer, DbInitializer>();
            services.AddSingleton<IConnectionMultiplexer>((serviceProvider) => {


                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!);
            
            });
            return services;
        
        
        }
    }
}
