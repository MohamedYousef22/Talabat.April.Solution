using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Specification.Producr_Specx
{
    public class ProductWithBrandAndCategorySpecifications:BaseSpecification<Product>
    {
        public ProductWithBrandAndCategorySpecifications( ProductSpecParams specParams) 
            :base(P=>
                        (string.IsNullOrEmpty(specParams.Search)||P.Name.ToLower().Contains(specParams.Search))
                         &&
                        (!specParams.BrandId.HasValue    || P.BrandId    == specParams.BrandId.Value)
                        && 
                        ( !specParams.CategoryId.HasValue || P.CategoryId == specParams.CategoryId.Value) 
            
            )
        {
            AddIncludes();
            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "priceAsc":
                        AddOrderBy(P => P.Price);
                        break;

                    case "priceDesc":
                        AddOrderByDesc(P => P.Description);
                        break;
                    default:
                        AddOrderBy(P => P.Name);
                        break;
                }


            }
            else
                AddOrderBy(P => P.Name);

            ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);

        }

        public ProductWithBrandAndCategorySpecifications(int id) : base(P=>P.Id==id)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            Includes.Add(P => P.Brand);
            Includes.Add(P => P.Category);

        }

    }
}
