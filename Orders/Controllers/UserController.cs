using System.Runtime.InteropServices;
using Application.DTOs.User;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;

        public UserController(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        [ProducesResponseType(201)]
        [ProducesResponseType(409)]
        public async Task<ActionResult> Register(RegisterRequest registerRequest)
        {
            var existingUser = await _userRepository.GetByEmailAsync(registerRequest.Email);
            if (existingUser != null)
                return Conflict(new { message = "Email is already registered." });

            var newUser = new User { FullName = registerRequest.FullName, Email = registerRequest.Email, Role = UserRole.Customer, IsDeleted = false };
            newUser.PassWordHash = _passwordHasher.HashPassword(newUser, registerRequest.PassWord);
            await _userRepository.AddAsync(newUser);
            return Created(); //StatusCode(StatusCodes .Status201Created);

        }
        [HttpPost("login")]
        [ProducesResponseType(401)]
        [ProducesResponseType(200)]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest loginRequest)
        {
            var user = await _userRepository.GetByEmailAsync(loginRequest.Email);
            if (user == null)
                return Unauthorized();

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PassWordHash, loginRequest.PassWord);
            if (verify == PasswordVerificationResult.Failed)
                return Unauthorized();
            var (token, expires) = _tokenService.CreateToken(user);
            return Ok(new LoginResponse { DisplayName = user.FullName, Token = token, ExpiresAt = expires });
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll([FromQuery] int pageNo=1 ,int pageSize=10)
        {
            if (pageNo < 1 || pageSize < 1) 
                return BadRequest("pageNo and pageSize must be greater than 0");

            var users = await _userRepository.GetUsersAsync(pageNo ,pageSize);
            return Ok(users);
        }
    }
}
