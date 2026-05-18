using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Entities.OrderAggregate;

namespace Talabat.Repository.Data
{
    public static class StoreContextSeed
    {
        public async static Task Seedasync(StoreContext _dbcontext) 
        {
            if (_dbcontext.ProductBrands.Count()==0)
            {
                var brandsData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/brands.json");
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);

                if (brands?.Count() > 0)
                {

                    foreach (var brand in brands)
                    {
                        _dbcontext.Set<ProductBrand>().Add(brand);


                    }
                    await _dbcontext.SaveChangesAsync();
                } 
            }

            if (_dbcontext.ProductCategories.Count() == 0)
            {
                var categoriesData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/categories.json");
                var catigories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);

                if (catigories?.Count() > 0)
                {

                    foreach (var category in catigories)
                    {
                        _dbcontext.Set<ProductCategory>().Add(category);


                    }
                    await _dbcontext.SaveChangesAsync();
                }
            }

            if (_dbcontext.Products.Count() == 0)
            {
                var pruductsData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(pruductsData);

                if (products?.Count() > 0)
                {

                    foreach (var product in products)
                    {
                        _dbcontext.Set<Product>().Add(product);


                    }
                    await _dbcontext.SaveChangesAsync();
                }
            }

            if (_dbcontext.DeliveryMethods.Count() == 0)
            {
                var deliveryMethodsData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/delivery.json");
                var deliveryMethods = JsonSerializer.Deserialize < List <DeliveryMethod>>(deliveryMethodsData);

                if (deliveryMethods?.Count() > 0)
                {

                    foreach (var deliveryMethod in deliveryMethods)
                    {
                        _dbcontext.Set<DeliveryMethod>().Add(deliveryMethod);


                    }
                    await _dbcontext.SaveChangesAsync();
                }
            }

        }
    }
}
