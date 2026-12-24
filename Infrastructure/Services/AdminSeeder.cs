using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{

    public sealed class AdminSeeder
    {
        private readonly IPasswordHasher<User> _hasher;
        private readonly IConfiguration _config;
        private readonly ILogger<AdminSeeder> _logger;
        private readonly IUserRepository _userRepository;

        public AdminSeeder(IPasswordHasher<User> hasher, IConfiguration config, ILogger<AdminSeeder> logger, IUserRepository userRepository)
        {
            _hasher = hasher;
            _config = config;
            _logger = logger;
            _userRepository = userRepository;
        }

        public async Task SeedAdminAsync()
        {
            var email = _config["SeedAdmin:Email"]?.Trim().ToLowerInvariant();
            var password = _config["SeedAdmin:PassWord"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            //var existing = await _context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
            var existingUser = await _userRepository.GetByEmailAsync(email);
            if (existingUser != null)
                return; // Idempotent: do not overwrite on restarts

            var admin = new User
            {
                FullName = _config["SeedAdmin:FullName"] ?? "System Admin",
                Email = email,
                Role = UserRole.Admin,
                IsDeleted = false
            };

            admin.PassWordHash = _hasher.HashPassword(admin, password);
            await _userRepository.AddAsync(admin);
            _logger.LogInformation("Seeded initial Admin user {Email}", email);
        }
    }

}
