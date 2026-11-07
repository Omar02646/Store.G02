
using AutoMapper;
using Domain.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Persistence;
using Persistence.Data;
using Persistence.Repositories;
using Services;
using Services.Abstractions;
using Services.MappingProfiles;
using Shared;
using Shared.ErrorsModels;
using Store.G02.Api.Extensions;
using Store.G02.Api.MiddleWares;
using System.Reflection;
using System.Threading.Tasks;

namespace Store.G02.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);




            builder.Services.RegisterAllServices(builder.Configuration);




            var app = builder.Build();






           await app.ConfigureMiddlewares();







            app.Run();
        }
    }
}
