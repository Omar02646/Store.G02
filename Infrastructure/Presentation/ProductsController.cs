using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Abstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IServiceManager serviceManager) : ControllerBase
    {
       

        [HttpGet]
        public async Task<IActionResult> GetAllProductsAsync()
        {

           var products= await serviceManager.ProductService.GetAllProductsAsync();
            if (products is null) return BadRequest();
           return Ok(products);


        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductsByIdAsync(int id)
        {

           var product= await serviceManager.ProductService.GetProductByIdAsync(id);
            if (product is null) return NotFound();
            return Ok(product); 


        }

        [HttpGet("GetAllTypes")]
        public async Task<IActionResult> GetAllTypesAync()
        {
            var types = await serviceManager.ProductService.GetAllTypesAync();
            if (types is null) return BadRequest();

            return Ok(types);




        }

        [HttpGet("GetAllBrands")]
        public async Task<IActionResult> GetAllBrandAsync()
        {

            var Brands = await serviceManager.ProductService.GetAllBrandAsync();
            if (Brands is null) return BadRequest();
            return Ok(Brands);


        }











    } 
}
