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
using Talabat.Core.Specification.OrderSpecs;

namespace Talabat.Services
{
    public class OrderService : IOrderSevice
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentService _paymentService;

        public OrderService(IBasketRepository basketRepository
           ,IUnitOfWork unitOfWork,IPaymentService paymentService)
        {
            _basketRepository = basketRepository;
           _unitOfWork = unitOfWork;
            _paymentService = paymentService;
        }
        public async Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shipingAdress)
        {
            //1.Get Basket From Basket Repo
            var basket = await _basketRepository.GetBasketAsync(basketId);

            //02 Get Selected Item At Basket From Product Repo
            var OrderItems=new List<OrderItem>();
            if(basket?.Items?.Count > 0)
            {
                var productResponse = _unitOfWork.Repository<Product>();
                foreach (var item in basket.Items)
                {
                    var product = await productResponse.GetByIdAsync(item.Id);
                    var productItemOrdered = new ProductItemOrder(item.Id, product.Name, product.PictureUrl);
                    var orderItem=new OrderItem(productItemOrdered,product.Price,item.Quantity);
                    OrderItems.Add(orderItem);
                }
            }

            //03. Calculate Sub Total
            var subTotal = OrderItems.Sum(OrderItem => OrderItem.Price * OrderItem.Quantity);
            
            //04. Get DeliveryMethod Fro Delivery Repo
            var deliveryMethod=await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(deliveryMethodId);

            //05 Create Order
            var Spec = new OrderWithPaymentIntentSpec(basket.PaymentIntentId);
            var Exorder=await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(Spec);
            if(Exorder is not null)
            {
                _unitOfWork.Repository<Order>().DeleteAsync(Exorder);
                await _paymentService.CreateOrUpdatePaymentIntent(basketId);
            }
            var order=new Order(buyerEmail,shipingAdress,deliveryMethod,OrderItems,subTotal,basket.PaymentIntentId);

            await _unitOfWork.Repository<Order>().AddAsync(order);

            //06 Save At Database
            var Result=await _unitOfWork.CompleteAsync();
            if (Result <= 0) return null;
            return order;

        }

        public async Task<IReadOnlyList<Order>> GetOrderForUserAsync(string buyerEmail)
        {
            var ordersRepo = _unitOfWork.Repository<Order>();
            var spec=new OrderSpecifications(buyerEmail);
            var orders=await ordersRepo.GetAllWithSpecAsync(spec);
            return orders;
        }
        public Task<Order?> GetOrderByIdForUserAsync(int orderId, string buyerEmail)
        {
            var orderRepo= _unitOfWork.Repository<Order>();
            var orderSpes=new OrderSpecifications(orderId, buyerEmail);
            var order=orderRepo.GetEntityWithSpecAsync(orderSpes);
            return order;
        }

        public Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync()
        {
           var deliveryMehodsRepo=_unitOfWork.Repository<DeliveryMethod>();
            var deliveryMethods= deliveryMehodsRepo.GetAllAsync();
            return deliveryMethods;
        }
    }
}
