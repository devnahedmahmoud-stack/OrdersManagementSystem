using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.User;
using Domain.Entities;

namespace Application.Mapping
{
    public static class UserMapping
    {
        public static UserDto ToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
               // Role = user.Role
            };
        }
    }
}
