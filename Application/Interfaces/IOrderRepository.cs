using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Orders;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<OrderDto?> GetByIdAsync(int id);
        Task<IReadOnlyList<OrderDto>> GetOrdersAsync(int pageNo, int pageSize);
        Task<IReadOnlyList<OrderDetailsDto>> GetOrderDetailsAsync(int id);
        Task<IReadOnlyList<OrderDto>> GetCustomerOrdersAsync(int customerId, int pageNo, int pageSize);
        Task<CustomerTotalOrdersDto?> GetCustomerTotalOrdersAsync(int customerId);
        Task<IReadOnlyList<OrderDto>> GetOrdersDuringAsync(DateTime fromDate, DateTime toDate, int pageNo, int pageSize);
        Task<int> AddAsync(Order order);
        Task<Order?> FindAsync(int id);
        Task UpdateAsync(int id, Order order);
        Task<bool> DeleteAsync(int id);
    }
}
