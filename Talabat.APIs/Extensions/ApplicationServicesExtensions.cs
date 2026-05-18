using Microsoft.AspNetCore.Mvc;
using Talabat.APIs.Errors;
using Talabat.Core;
using Talabat.Core.Repository.Contract;
using Talabat.Core.Service;
using Talabat.Repository;
using Talabat.Services;

namespace Talabat.APIs.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection Services)
        {
            Services.AddScoped(typeof(IPaymentService), typeof(PaymentService));

            Services.AddScoped(typeof(IProductService), typeof(ProductService));

            Services.AddScoped(typeof(IUnitOfWork),typeof(UnitOfWork));
           // Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            Services.AddScoped(typeof(IBasketRepository), typeof(BasketRepository));
            Services.AddScoped(typeof(IOrderSevice), typeof(OrderService));

            Services.Configure<ApiBehaviorOptions>(Options =>
            {
                Options.InvalidModelStateResponseFactory = (ActionContext) =>
                {
                    var errors = ActionContext.ModelState
                                            .Where(P => P.Value.Errors.Count() > 0)
                                            .SelectMany(P => P.Value.Errors)
                                            .Select(E => E.ErrorMessage)
                                            .ToArray();

                    var ValidationErrorResponse = new APiValidationErrorResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(ValidationErrorResponse);
                };
            });

            return Services;
        }
    }
}
