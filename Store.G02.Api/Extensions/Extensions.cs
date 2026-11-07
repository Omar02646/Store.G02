using Domain.Contracts;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Persistence;
using Persistence.Identity;
using Services;
using Shared;
using Shared.ErrorsModels;
using Store.G02.Api.MiddleWares;
using System.Text;

namespace Store.G02.Api.Extensions
{
    public static class Extensions
    {


        public static IServiceCollection RegisterAllServices(this IServiceCollection services,IConfiguration configuration)
        {



            // Add services to the container.

            services.RegisterBuiltInServices();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.RegisterSwaggerServices();

            services.AddInfrastructureServices(configuration);
            services.AddIdentityServices();    


            services.AddApplicationServicesRegistration(configuration);



            services.ConfigureServices();

            services.ConfigureJwtServices(configuration);
          


            return services;
        
        }


        private static IServiceCollection RegisterBuiltInServices(this IServiceCollection services) { 



            // Add services to the container.

            services.AddControllers();
           


            return services;

        }
        private static IServiceCollection ConfigureJwtServices(this IServiceCollection services,IConfiguration configuration) {



            var jwtOptions = configuration.GetSection("JwtOptions").Get<JwtOptions>();
            services.AddAuthentication(options => {

                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;



            }).AddJwtBearer(options => {

                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,

                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),


                };
            });
            return services;
        }

        private static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {



            // Add services to the container.

            services.AddIdentity<AppUser, IdentityRole>().AddEntityFrameworkStores<StoreIdentityDbContext>();



            return services;

        }
        private static IServiceCollection RegisterSwaggerServices(this IServiceCollection services)
        {



            // Add services to the container.

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();



            return services;

        }

        private static IServiceCollection ConfigureServices(this IServiceCollection services)
        {



            services.Configure<ApiBehaviorOptions>(config =>
            {

                config.InvalidModelStateResponseFactory = (ActionContext) =>
                {
                    var errors = ActionContext.ModelState.Where(m => m.Value.Errors.Any())
                     .Select(m => new ValidationError()
                     {

                         Field = m.Key,
                         Error = m.Value.Errors.Select(errors => errors.ErrorMessage)


                     });

                    var response = new ValidationErrorResponse()
                    {

                        Errors = errors


                    };

                    return new BadRequestObjectResult(response);

                };


            });




            return services;

        }

        public async static Task<WebApplication> ConfigureMiddlewares(this WebApplication app)  
        {

           await app.InitializeDataBaseAsync();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.UseStaticFiles();

            app.UseGlobalErrorHandling();


            return app;


        }

        private async static Task<WebApplication> InitializeDataBaseAsync(this WebApplication app)
        {


           

            #region Data seeding

            using var scope = app.Services.CreateScope();

            var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();

            await dbInitializer.InitializeAsync();
            await dbInitializer.InitializeIdentityAsync();

            #endregion

            return app;


        }

        private  static WebApplication UseGlobalErrorHandling(this WebApplication app) 
        {




            app.UseMiddleware<GlobalErrorHandlingMiddleWare>();
            return app;


        }

    }
}
