using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Application.DTOs.Orders;
using Application.Interfaces;
using Application.Mapping;
using Azure;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class OrderRepository:IOrderRepository
    {
        private readonly AppDBContext _context;

        public OrderRepository(AppDBContext context)
        {
            _context = context;
        }
        public async Task<OrderDto?>GetByIdAsync(int id)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o=>o.Id==id && !o.IsDeleted)
                .Select(o=>OrderMapping.ToDto(o))
                .FirstOrDefaultAsync();                
        }
        public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync(int pageNo, int pageSize)
        {
            var orders= await _context.Orders
                .AsNoTracking()
                .OrderBy(o=>o.Id)
                .Where(o => !o.IsDeleted)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(o=>OrderMapping.ToDto(o))
                .ToListAsync();

            return orders;
        }
        public async Task<IReadOnlyList <OrderDetailsDto>> GetOrderDetailsAsync(int id)
        {
            //var orderExist = await _context.Orders.FindAsync(id);
            //if (orderExist == null || orderExist.IsDeleted)
            //    return null;

            return await _context.OrderItems
                .Include(item=>item.Product)
                .AsNoTracking()
                .Where(oi => oi.OrderId==id)
                .OrderBy(oi => oi.OrderId)                
                .ThenBy(oi=>oi.Id)
                .Select(oi => OrderMapping.ToOrderDetailsDto(oi))
                .ToListAsync();
        }
        public async Task<IReadOnlyList<OrderDto>> GetCustomerOrdersAsync(int customerId, int pageNo, int pageSize)
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o =>o.UserId==customerId && !o.IsDeleted)
                .OrderBy(o => o.Id)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(o => OrderMapping.ToDto(o))                
                .ToListAsync();

            return orders;

        }

        public async Task<CustomerTotalOrdersDto?> GetCustomerTotalOrdersAsync(int customerId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == customerId && !o.IsDeleted)                                
                .GroupBy(o=>o.UserId)                
                .Select(g => OrderMapping.ToCustomerTotalOrdersDto(g.Count(),g.Sum(o=>o.Total)))
                .FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<OrderDto>> GetOrdersDuringAsync(DateTime fromDate, DateTime toDate, int pageNo, int pageSize)
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate>=fromDate && o.OrderDate<=toDate && !o.IsDeleted)
                .OrderBy(o => o.Id)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(o => OrderMapping.ToDto(o))
                .ToListAsync();

            return orders;

        }

        public async Task<int> AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order.Id;
        }
        public async Task<Order?> FindAsync(int id)
        {
            //var order=await _context.Orders.FindAsync(id);
            var order = await _context.Orders
                .Include(o=>o.OrderItems)
                .FirstOrDefaultAsync(o=>o.Id==id);
            return order;
        }
        public async Task UpdateAsync(int id, Order order)
        {
            var orderExist = await _context.Orders.FindAsync(id);
            if (orderExist == null)
                return ;

            _context.Update(order);
            await _context.SaveChangesAsync();
            return;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return false;

            order.IsDeleted=true;
            _context.Update(order);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
