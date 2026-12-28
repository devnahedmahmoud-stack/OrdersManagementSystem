using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;

namespace Infrastructure.Repositories
{
    public class OrderRepository:IOrderRepository
    {
        private readonly AppDBContext _context;

        public OrderRepository(AppDBContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order.Id;
        }
        public async Task<Order?> FindAsync(int id)
        {
            var order=await _context.Orders.FindAsync(id);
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
