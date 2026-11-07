using Domain.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class ProductWithCountSpecifications:BaseSpecifications<Product,int>
    {
        public ProductWithCountSpecifications(ProductSpecificationsParemeters specParams)
            :base(

                  p =>
                 (string.IsNullOrEmpty(specParams.search) || p.Name.ToLower().Contains(specParams.search.ToLower()))
                  &&
                 (!specParams.brandId.HasValue || p.BrandId == specParams.brandId)
                 &&
                 (!specParams.typeId.HasValue || p.TypeId == specParams.typeId)




                 )
        {
            
        }



    }
}
