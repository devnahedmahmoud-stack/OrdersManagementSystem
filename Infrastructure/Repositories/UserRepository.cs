using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.User;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository:IUserRepository
    {
        private readonly AppDBContext _dbContext;

        public UserRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            var normalEmail = email.ToLowerInvariant();
            var user = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u=>u.Email.ToLower()==normalEmail);
            return user;    
            //if (user != null)
            //{
            //    return UserMapping.ToDto (user);
            //}
            //return null;               
        }
        public async Task<int> AddAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return user.Id;
        }
    }
}
