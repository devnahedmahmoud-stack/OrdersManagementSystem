using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.User;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<int> AddAsync(User user);
        Task<IReadOnlyList<UserDto>> GetUsersAsync(int pageNo=1,int pageSize=10);
        
    }
}
