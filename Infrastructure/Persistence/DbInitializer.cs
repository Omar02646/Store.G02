using Domain.Contracts;
using Domain.Models;
using Domain.Models.Identity;
using Domain.Models.Order;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Persistence.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence
{
    public class DbInitializer : Domain.Contracts.IDbInitializer
    {
        private readonly StoreDbContext _dbContext;
        private readonly StoreIdentityDbContext _IdentitydbContext;
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public DbInitializer(StoreDbContext dbContext, StoreIdentityDbContext IdentitydbContext,
            UserManager<AppUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            this._dbContext = dbContext;
            _IdentitydbContext = IdentitydbContext;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public async Task InitializeAsync()
        {


            try
            {
                //Creates Database If Doesnt Exists && Apply To Any Pending Migrations


                if (_dbContext.Database.GetPendingMigrations().Any())
                {

                    await _dbContext.Database.MigrateAsync();

                }

                //Seeding Data

                //Seeding Product type from json file

                if (!_dbContext.ProductType.Any())
                {

                    var typesdata = await File.ReadAllTextAsync(@"..\Infrastructure\Persistence\Data\Seeding\types.json");

                    var types = JsonSerializer.Deserialize<List<ProductType>>(typesdata);

                    if (types is not null && types.Any())
                    {
                        await _dbContext.ProductType.AddRangeAsync(types);
                        await _dbContext.SaveChangesAsync();
                    }

                }


                //Seeding Product Brand from json file


                if (!_dbContext.ProductBrand.Any())
                {

                    var Branddata = await File.ReadAllTextAsync(@"..\Infrastructure\Persistence\Data\Seeding\brands.json");

                    var Brands = JsonSerializer.Deserialize<List<ProductBrand>>(Branddata);

                    if (Brands is not null && Brands.Any())
                    {
                        await _dbContext.ProductBrand.AddRangeAsync(Brands);
                        await _dbContext.SaveChangesAsync();
                    }

                }
                //Seeding Product from json file

                if (!_dbContext.Products.Any())
                {

                    var Productdata = await File.ReadAllTextAsync(@"..\Infrastructure\Persistence\Data\Seeding\products.json");

                    var Products = JsonSerializer.Deserialize<List<Product>>(Productdata);

                    if (Products is not null && Products.Any())
                    {
                        await _dbContext.Products.AddRangeAsync(Products);
                        await _dbContext.SaveChangesAsync();
                    }

                }
                //Seeding Delivery Method from json file

                if (!_dbContext.DeliveryMethods.Any())
                {

                    var DeliveryMethodData = await File.ReadAllTextAsync(@"..\Infrastructure\Persistence\Data\Seeding\delivery.json");

                    var DeliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(DeliveryMethodData);

                    if (DeliveryMethods is not null && DeliveryMethods.Any())
                    {
                        await _dbContext.DeliveryMethods.AddRangeAsync(DeliveryMethods);
                        await _dbContext.SaveChangesAsync();
                    }

                }
            }
            catch (Exception e)
            {

                throw;
            }




        }

        public async Task InitializeIdentityAsync()
        {
            //Create Database if dont exist && Apply Any Pending Migrations
            if (_IdentitydbContext.Database.GetPendingMigrations().Any()) 
            {
            
               await _IdentitydbContext.Database.MigrateAsync();  
            }


            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole() { 
                
                Name="Admin"

                
                });
                await roleManager.CreateAsync(new IdentityRole() { 
                
                Name="SuperAdmin"

                
                });
            
            }

            //Seeding Data

            if (!userManager.Users.Any())
            {
                var SuperAdminUser = new AppUser()
                {
                    DisplayName="Super Admin",
                    Email="SuperAdmin@gmail.com",
                    UserName="SuperAdmin",
                    PhoneNumber="0123456789"
                };
                var AdminUser = new AppUser()
                {
                    DisplayName = "Admin",
                    Email = "Admin@gmail.com",
                    UserName = "Admin",
                    PhoneNumber = "0123456789"
                };

              await  userManager.CreateAsync(SuperAdminUser,"P@ssW0rd");
               await userManager.CreateAsync(AdminUser,"P@ssW0rd");


               await userManager.AddToRoleAsync(SuperAdminUser, "SuperAdmin");
               await userManager.AddToRoleAsync(AdminUser, "Admin");
            }
        }
    }
}
