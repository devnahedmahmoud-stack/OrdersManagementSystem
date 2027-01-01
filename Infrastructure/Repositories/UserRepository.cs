using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Application.DTOs.User;
using Application.Interfaces;
using Application.Mapping;
using Azure;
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
                .FirstOrDefaultAsync(u=>u.Email.ToLower()==normalEmail && !u.IsDeleted);
            return user;                              
        }
        public async Task<int> AddAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return user.Id;
        }
        public async Task<IReadOnlyList<UserDto>> GetUsersAsync(int pageNo,int pageSize)
        {
            return await _dbContext.Users
                .AsNoTracking()
                .Where(u => !u.IsDeleted)
                .Skip((pageNo - 1) * pageSize).Take(pageSize)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role.ToString()
                }).ToListAsync();
        }
    }
}
