using Domain.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IProductService
    {

        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int Id);
        Task<IEnumerable<BrandDto>> GetAllBrandAsync();
        Task<IEnumerable<TypeDto>> GetAllTypesAync();




    }
}
