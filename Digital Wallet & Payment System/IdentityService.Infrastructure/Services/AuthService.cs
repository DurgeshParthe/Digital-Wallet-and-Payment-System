using IdentityService.Application.DTO.Auth;
using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;
using IdentityService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ITokenService _tokenService;

        public AuthService(ApplicationDbContext context, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
        {
            _context = context;
            _hasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var userExist = await _context.Users.AnyAsync(u => u.Email == email);

            if (userExist)
            {
                return DuplicateUser();
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = email,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            user.PasswordHash = _hasher.HashPassword(user, request.Password);
            await _context.Users.AddAsync(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
               when (ex.InnerException is SqlException
               { Number: 2601 or 2627 })
            {
                return DuplicateUser();
            }

            return new RegisterResponseDto
            {
                IsSuccess = true,
                IsDuplicate = false,
                UserId = user.Id,
                Message = "User registration successfully"
            };

        }

        private static RegisterResponseDto DuplicateUser()
        {
            return new RegisterResponseDto
            {
                IsSuccess = false,
                IsDuplicate = true,
                Message = "Email already Registered"
            };

        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !user.IsActive)
            {
                return new LoginResponseDto();
            }

            var passwordResult = _hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
                );

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                new LoginResponseDto();
            }

            if (passwordResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _hasher.HashPassword(user, request.Password);

                await _context.SaveChangesAsync();  
            }

            var (token, expiresAt) = _tokenService.GenerateToken(user);

            return new LoginResponseDto()
            {
                IsSuccess = true,
                Message = "Login successful.",
                AccessToken = token,
                ExpireAt = expiresAt
            };
        }
    }
}
