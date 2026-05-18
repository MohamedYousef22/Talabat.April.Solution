using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.APIs.Dtos;
using Talabat.APIs.Errors;
using Talabat.Core.Entities.OrderAggregate;
using Talabat.Core.Service;

namespace Talabat.APIs.Controllers
{
   
    public class OrdersController : BaseApiController
    {
        private readonly IOrderSevice _orderSevice;
        private readonly IMapper _mapper;

        public OrdersController(IOrderSevice orderSevice,IMapper mapper)
        {
            _orderSevice = orderSevice;
            _mapper = mapper;
        }

        [ProducesResponseType(typeof(OrderToReturnDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
        {
            var address=_mapper.Map<AddressDto,Address>(orderDto.ShippingAddress);
            var order = await _orderSevice.CreateOrderAsync(orderDto.BuyerEmail, orderDto.BasketId, orderDto.DeliveryMehodId, address);
            if (order is null) return BadRequest(new APiResponse(400));
            return Ok(_mapper.Map<Order, OrderToReturnDto>(order));

        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrderForUser(string email)
        {
            var orders=await _orderSevice.GetOrderForUserAsync(email);
            return Ok (_mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderToReturnDto>>(orders));
        }


        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APiResponse), StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        [Authorize]

        public async Task<ActionResult<OrderToReturnDto>> GetOrderForUser(int id ,string email)
        {
            var order=await _orderSevice.GetOrderByIdForUserAsync(id,email);
            if (order is null) return NotFound(new APiResponse(400));
            return Ok(_mapper.Map<OrderToReturnDto>(order));
        }


        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods()
        {
            var deliveryMethods=await _orderSevice.GetDeliveryMethodsAsync();
            return Ok(deliveryMethods);
        }
    }
}
