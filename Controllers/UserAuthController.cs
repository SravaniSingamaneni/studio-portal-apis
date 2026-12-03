using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using studio_portal_apis.DBContext;
using studio_portal_apis.Infrastructure.Entities;
using studio_portal_apis.Models;
using studio_portal_apis.Services;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace studio_portal_apis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public UserAuthController(
            AppDbContext context,
            TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        // --------- User Sign up API call ---------------------
        [HttpPost("register")]
        public async Task<IActionResult> Register(SignUpRequest request)
        {
            var exists = await _context.Users
                .AnyAsync(x =>
                    x.Email == request.Email);

            if (exists)
                return BadRequest(
                    "User already exists");

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = PasswordHelper.HashPassword(request.Password),
                ConfirmPasswordHash= PasswordHelper.HashPassword(request.ConfirmPassword),
                CreatedDate = DateTime.UtcNow
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Ok("User Registered");
        }

        // ------------ User Sign In API Call -------------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login(SignInRequest request)
        {
            var hash =
              PasswordHelper.HashPassword(
                 request.Password);

            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == request.Email &&
                    x.PasswordHash == hash);

            if (user == null)
                return Unauthorized();

            var token =
                _tokenService.GenerateToken(user);

            return Ok(new SignInResponse
            {
                Token = token,
                Email = user.Email,
                UserFullName = user.FullName                    
            });
        }
        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return Ok("Authorized User");
        }
    }
}
