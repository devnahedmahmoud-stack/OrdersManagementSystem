using System.Security.Claims;
using Application.DTOs.Orders;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : BaseApiController // ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderController(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        //private int CurrentUserId => int.Parse(User.FindFirstValue("sub")!);
        //private int CurrentUserId
        //{
        //    get
        //    {
        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
        //            ?? User.FindFirstValue("sub");

        //        if (string.IsNullOrEmpty(userId))
        //            throw new UnauthorizedAccessException("User ID claim is missing.");

        //        return int.Parse(userId);
        //    }
        //}

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] PostOrderRequest request)
        {
            if (request == null || request.postOrderItems == null || request.postOrderItems.Count == 0)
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
            order.UserId = CurrentUserId;

            var id = await _orderRepository.AddAsync(order);

            return CreatedAtAction(nameof(GetById), new { id }, OrderMapping.ToDto(order));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<OrderDto>> Update(int id, [FromBody] PostOrderRequest request)
        {
            var order = await _orderRepository.FindAsync(id);
            if (order == null || order.IsDeleted)
                return NotFound("Order not found.");

            if (order.UserId != CurrentUserId)
                return Forbid();

            if (request == null || request.postOrderItems == null || request.postOrderItems.Count == 0)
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

            order.Total = request.postOrderItems.Sum(item => item.Quantity * existingProducts[item.ProductId].Price);
            order.OrderItems = request.postOrderItems
                .Select(item => OrderMapping.ToOrderItem(item, existingProducts[item.ProductId].Price))
                .ToList();

            await _orderRepository.UpdateAsync(id, order);

            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var order = await _orderRepository.FindAsync(id);
            if (order == null || order.IsDeleted)
                return NotFound();

            if (order.UserId != CurrentUserId)
                return Forbid();

            await _orderRepository.DeleteAsync(id);
            return NoContent();
        }

        [Authorize]
        [HttpGet("{id:int}")]        
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                return NotFound("Order not found.");
            if (order.UserId != CurrentUserId)
                return Forbid();
            return Ok(order);
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll(int pageNo=1, int pageSize=10)
        {
            if (pageNo < 0 || pageSize < 0)
                return BadRequest("PageNo and pageSize values cannot be negative.");

            var orders =await _orderRepository.GetOrdersAsync(pageNo, pageSize);
            return Ok(orders);

        }

        [Authorize]
        [HttpGet("GetOrderDetails")]        
        public async Task<ActionResult<OrderDetailsDto>> GetOrderDetails(int id)
        {
            var order = await _orderRepository.FindAsync(id);
            if (order == null || order.IsDeleted)
                return NotFound("Order not found.");
            if (order.UserId != CurrentUserId)
                return Forbid();
            var orderItems=await _orderRepository.GetOrderDetailsAsync (id);
            return Ok(orderItems);
        }

        [Authorize]
        [HttpGet("GetCustomerOrders")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetCustomerOrders(int pageNo = 1, int pageSize = 10)
        {
            if (pageNo < 0 || pageSize < 0)
                return BadRequest("PageNo and pageSize values cannot be negative.");

            var order = await _orderRepository.GetCustomerOrdersAsync(CurrentUserId,  pageNo ,  pageSize );
            return Ok(order);
        }

        [Authorize]
        [HttpGet("GetCustomerTotalOrders")]
        public async Task<ActionResult<CustomerTotalOrdersDto>> GetCustomerTotalOrders()
        {            
            var report = await _orderRepository.GetCustomerTotalOrdersAsync(CurrentUserId);
            if (report == null)
                report=new CustomerTotalOrdersDto
                {
                    TotalOrdersCount = 0,
                    Total = 0
                };

            return Ok(report);
        }


        [Authorize(Policy ="AdminOnly")]
        [HttpGet("GetOrdersDuringPeriod")]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrdersDuringPeriod(DateTime fromDate, DateTime toDate, int pageNo, int pageSize)
        {
            if (pageNo < 0 || pageSize < 0)
                return BadRequest("PageNo and pageSize values cannot be negative.");

            var orders = await _orderRepository.GetOrdersDuringAsync(fromDate, toDate, pageNo, pageSize);
            return Ok(orders);

        }


    }
}
