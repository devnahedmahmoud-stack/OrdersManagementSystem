using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Orders;
using Domain.Entities;

namespace Application.Mapping
{
    public static class OrderMapping
    {
        public static OrderDto ToDto(Order order)
        {
            return new OrderDto
            {
                OrderNo = order.Id,
                OrderDate = order.OrderDate,
                //public decimal? Shipping { get; set; }
                Total = order.Total,  
                UserId= order.UserId
                //public string? Address { get; set; }        
                //orderDetails = order.OrderItems
                //.Select(item => ToOrderDetailsDto(item))
                //.ToList()
            };
        }

        public static OrderDetailsDto ToOrderDetailsDto(OrderItem orderItem)
        {
            return new OrderDetailsDto
            {
                Id = orderItem.Id,
                Quantity = orderItem.Quantity,
                Price = orderItem.Price,
                OrderId = orderItem.OrderId,
                ProductName = orderItem.Product.Name

            };
        }

        public static Order ToOrder(PostOrderRequest orderRequest, Dictionary<int, Product> products)
        {
            return new Order
            {
                Total = orderRequest.postOrderItems.Sum(item => item.Quantity * products[item.ProductId].Price),
                //public int UserId { get; set; }
                OrderItems = orderRequest.postOrderItems.
                Select(item => ToOrderItem(item, products[item.ProductId].Price))
                .ToList(),
                IsDeleted = false
            };
        }

        public static OrderItem ToOrderItem(PostOrderItemRequest orderItemRequest,decimal itemPrice)
        {
            return new OrderItem
            {
                ProductId = orderItemRequest.ProductId,
                Quantity = orderItemRequest.Quantity,
                Price = itemPrice
            };
        }

        public static CustomerTotalOrdersDto ToCustomerTotalOrdersDto(int ordersCount,decimal total)
        {
            return new CustomerTotalOrdersDto
            {
                TotalOrdersCount= ordersCount,
                Total= total
            };
        }

    }
}
