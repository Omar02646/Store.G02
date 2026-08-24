using AutoMapper;
using Domain.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class ProductProfile:Profile
    {

        public ProductProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(D=>D.BrandName,O=>O.MapFrom(S=>S.ProductBrand.Name))
                .ForMember(D=>D.TypeName,O=>O.MapFrom(S=>S.ProductType.Name))
                ;
           
            
            ////////////////////////////////////////////////////
            ///


            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();

        }


    }
}
