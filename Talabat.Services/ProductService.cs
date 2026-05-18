using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Service;
using Talabat.Core.Specification.Producr_Specx;

namespace Talabat.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<Product>> GetProductsAsync(ProductSpecParams specParams)
        {
            var spec = new ProductWithBrandAndCategorySpecifications(specParams);
            var Products = await _unitOfWork.Repository<Product>().GetAllWithSpecAsync(spec);
            return Products;
        }

        public async Task<Product?> GetProductAsync(int PrpductId)
        {
            var spec = new ProductWithBrandAndCategorySpecifications(PrpductId);
            var Product = await _unitOfWork.Repository<Product>().GetEntityWithSpecAsync(spec);
            return Product;
        }

        public async Task<int> GetCountAsync(ProductSpecParams specParams)
        {
            var countSpec = new ProductWithFiltrationForCountAsync(specParams);
            var Count = await _unitOfWork.Repository<Product>().GetCountWithSpecAsync(countSpec) ;
            return Count;
        }
        public async Task<IReadOnlyList<ProductBrand>> GetBrandsAsync()
         =>await _unitOfWork.Repository<ProductBrand>().GetAllAsync();

        public async Task<IReadOnlyList<ProductCategory>> GetCategoriesAsync()
         => await _unitOfWork.Repository<ProductCategory>().GetAllAsync();
    }




}
