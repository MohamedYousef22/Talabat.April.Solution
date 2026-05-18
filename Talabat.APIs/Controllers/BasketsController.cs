using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.APIs.Dtos;
using Talabat.Core.Entities;
using Talabat.Core.Repository.Contract;

namespace Talabat.APIs.Controllers
{
   
    public class BasketsController :BaseApiController
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketsController(IBasketRepository basketRepository,IMapper mapper)
        {
           _basketRepository = basketRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<CustomerBasket>> GetCustomerBasket(string id)
        {
            var Basket = await _basketRepository.GetBasketAsync(id);

            ///if (Basket is null)
            ///{
            ///    return new CustomerBasket(id);
            ///}
            ///else
            ///    return Basket;

            return Basket is null ? new CustomerBasket(id) : Basket;

        }


        [HttpPost]
        public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasketDto basket)
        {
            var mappedBasket=_mapper.Map<CustomerBasketDto, CustomerBasket>(basket);
            var CreateOrUpdate=await _basketRepository.UpdateBasketAsync(mappedBasket);

            if (CreateOrUpdate is null) return BadRequest(400);

            return Ok(CreateOrUpdate);


        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteBasket(string id)
        {
            return await _basketRepository.DeleteBasketAsync(id);

        }

        
    }
}
