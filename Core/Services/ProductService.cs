using AutoMapper;
using Domain.Contracts;
using Domain.Models;
using Services.Abstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductService(IUnitOfWork unitOfWork,IMapper mapper) : IProductService
    {

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
           var Products=await unitOfWork.GetRepository<Product,int>().GetAllAsync();


            var result= mapper.Map<IEnumerable<ProductDto>>(Products);

            return result;
        }


        public async Task<ProductDto?> GetProductByIdAsync(int Id)
        {
          var Product= await unitOfWork.GetRepository<Product,int>().GetByIdAsync(Id);

            if (Product is null) return null;
      
           var result =mapper.Map<ProductDto>(Product);

            return result;

        }

        public async Task<IEnumerable<TypeDto>> GetAllTypesAync()
        {

            var Types =await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();

            var result = mapper.Map<IEnumerable<TypeDto>>(Types);

            return result;

        }
        public async Task<IEnumerable<BrandDto>> GetAllBrandAsync()
        {
            var Brands = await unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync();

            var result = mapper.Map<IEnumerable<BrandDto>>(Brands);

            return result;
        }

      
        

      

       

    }
}
