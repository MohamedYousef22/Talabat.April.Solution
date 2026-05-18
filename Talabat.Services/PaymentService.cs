using Microsoft.Extensions.Configuration;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Entities.OrderAggregate;
using Talabat.Core.Repository.Contract;
using Talabat.Core.Service;
using Product = Talabat.Core.Entities.Product;

namespace Talabat.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IConfiguration configuration,IBasketRepository basketRepository,IUnitOfWork unitOfWork)
        {
            _configuration = configuration;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string BasketId)
        {
            //Secret Key
            StripeConfiguration.ApiKey = _configuration["StripeSettings:Secretkey"];

            //Create Basket
            var basket=await _basketRepository.GetBasketAsync(BasketId);
            if (basket is null) return null;

            var ShippingPrice = 0m;
            //Create Payment Intent[Options=Total(Subtotal+Deliverymethodcost)]
            if (basket.DeliveryMethodId.HasValue)
            {
                 var deliveryMethod=await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(basket.DeliveryMethodId.Value);
                ShippingPrice = deliveryMethod.Cost;
            }

            //Check Price Of Items
            if(basket.Items.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                    var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);

                    if(item.Price!=product.Price)
                        item.Price = product.Price;
                }
            }


            var Service = new PaymentIntentService();
            PaymentIntent paymentIntent;

            //Create PaymentIntent
            if(string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var Options = new PaymentIntentCreateOptions()
                {
                    Amount = (long)basket.Items.Sum(item => item.Price * item.Quantity * 100) + (long)ShippingPrice * 100,
                    Currency = "usd",
                    PaymentMethodTypes=new List<string>() { "card"}

                };
                paymentIntent=await Service.CreateAsync(Options);
                basket.PaymentIntentId=paymentIntent.Id;
                basket.ClientSecret=basket.ClientSecret;
            }
            else
            {
                var Options = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)basket.Items.Sum(item => item.Price * item.Quantity * 100) + (long)ShippingPrice * 100,
                };
                paymentIntent=await Service.UpdateAsync(basket.PaymentIntentId,Options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = basket.ClientSecret;
            }

            await _basketRepository.UpdateBasketAsync(basket);
            return basket;
        }
    }
}
