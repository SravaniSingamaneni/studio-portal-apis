using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using studio_portal_apis.DBContext;
using studio_portal_apis.Infrastructure.Entities;
using studio_portal_apis.Models;
using studio_portal_apis.Services;

namespace studio_portal_apis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthController : ControllerBase
    {
        private readonly MongoDBContext _context;
        private readonly TokenService _tokenService;
        private readonly PasswordHasher<UsersEntity> _passwordHasher;

        public UserAuthController(
            MongoDBContext context,
            TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
            _passwordHasher = new PasswordHasher<UsersEntity>();
        }

        // --------- User Registration ----------------
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            SignUpRequest request)
        {
            var users = _context.GetUsersCollection<UsersEntity>();

            var email = request.Email.Trim().ToLowerInvariant();

            var existingUser = await users
                .Find(x => x.Email == email)
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                return BadRequest("User already exists");
            }

            var user = new UsersEntity
            {
                FullName = request.FullName,
                Email = email,
                CreatedDate = DateTime.Now
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user, request.Password);
            user.ConfirmPasswordHash =
                _passwordHasher.HashPassword(
                    user, request.ConfirmPassword);

            try
            {
                await users.InsertOneAsync(user);
            }
            catch (MongoWriteException ex)
                when (ex.WriteError.Category ==
                      ServerErrorCategory.DuplicateKey)
            {
                return Conflict("User already exists");
            }

            return Ok(new
            {
                success = true,
                message = "User registered successfully."
            });
        }

        // --------- User Login ----------------
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            SignInRequest request)
        {
            var users = _context.GetUsersCollection<UsersEntity>();

            var email = request.Email.Trim().ToLowerInvariant();

            var user = await users
                .Find(x => x.Email == email)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return Unauthorized(
                    "Invalid email or password");
            }

            var passwordResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    request.Password);

            if (passwordResult ==
                PasswordVerificationResult.Failed)
            {
                return Unauthorized(
                    "Invalid email or password");
            }            

            //Token generation
            var token = _tokenService.GenerateToken(user);

            // Save login history
            var loginTime = DateTime.Now;

            var loginHistory = new UserLoginHistoryEntity
            {
                UserId = user.Id!,
                Email = user.Email,
                LoginTime = loginTime,
                LogoutTime = null,
                Status = "Active",
                TokenExpiresAt = loginTime.AddMinutes(60)
            };

            var loginHistoryCollection =
                _context.GetLoginHistoryCollection<UserLoginHistoryEntity>();

            await loginHistoryCollection.InsertOneAsync(loginHistory);

            return Ok(new SignInResponse
            {
                Token = token,
                Email = user.Email,
                UserFullName = user.FullName
            });
        }

        // --------- User Profile ----------------
        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return Ok("Authorized User");
        }
    }
}