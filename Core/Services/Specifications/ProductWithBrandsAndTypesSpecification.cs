using Domain.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    public class ProductWithBrandsAndTypesSpecification:BaseSpecifications<Product,int>
    {


        public ProductWithBrandsAndTypesSpecification(int id):base(P=>P.Id==id)
        {

            ApplyIncludes();
        }

        
        public ProductWithBrandsAndTypesSpecification
            (ProductSpecificationsParemeters specParams)
            :base(
                 p=> 
                 (string.IsNullOrEmpty(specParams.search)|| p.Name.ToLower().Contains(specParams.search.ToLower()))
                 &&
                 (!specParams.brandId.HasValue||p.BrandId==specParams.brandId)
                 &&
                 (!specParams.typeId.HasValue||p.TypeId==specParams.typeId)
                   )
        {
            ApplyIncludes();

            ApplySorting(specParams.sort);
            ApplyPagination(specParams.PageIndex,specParams.PageSize);

        }




        private void ApplyIncludes()
        {
            AddIncludeExpression(P => P.ProductBrand);
            AddIncludeExpression(P => P.ProductType);

        }


        private void ApplySorting(string? sort)
        {
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort.ToLower())
                {




                    case "namedesc":
                        AddOrderByDescExpression(P => P.Name);
                        break;

                    case "priceasc":
                        AddOrderByExpression(P => P.Price);
                        break;

                    case "pricedesc":
                        AddOrderByDescExpression(P => P.Price);
                        break;

                    default:
                        AddOrderByExpression(P => P.Name);
                        break;


                }



            }
            else
            {
                AddOrderByExpression(P => P.Name);

            }



        }






    }
}
