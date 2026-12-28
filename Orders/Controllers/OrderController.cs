using System.Security.Claims;
using Application.DTOs.Orders;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderController(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        private int CurrentUserId=>int.Parse(User.FindFirstValue("sub")!);
        
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] PostOrderRequest request)
        {
            if (request == null || request.postOrderItems == null || request.postOrderItems.Count==0)
                return BadRequest("Enter order items");
            var requestedProductIds = request.postOrderItems
            .Select(i => i.ProductId)
            .Distinct()
            .ToList();

            var existingProducts = await _productRepository.ExistingOrderProducts(requestedProductIds);

            var missingProductIds = requestedProductIds
                .Except(existingProducts.Keys)
                .ToList();

            if (missingProductIds.Any())            
                return NotFound($"Products not found: {string.Join(", ", missingProductIds)}");
            
            if (request.postOrderItems.Any(item => item.Price <= 0))
                return BadRequest("All Prices must be greater than 0");

            if (request.postOrderItems.Any(item => item.Quantity <= 0))
                return BadRequest("All Quantities must be greater than 0");

            var order = OrderMapping.ToOrder(request, existingProducts);
            order.UserId=CurrentUserId;
            
            var id = await _orderRepository.AddAsync(order);

            return CreatedAtAction(nameof(GetById),new {id},OrderMapping.ToDto(order));
        }

        [HttpGet]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            return NotFound();
        }
    }
}
