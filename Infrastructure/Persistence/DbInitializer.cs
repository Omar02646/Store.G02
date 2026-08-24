using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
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

        public DbInitializer(StoreDbContext dbContext)
        {
            this._dbContext = dbContext;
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
            }
            catch (Exception e)
            {

                throw;
            }




        }
    }
}
