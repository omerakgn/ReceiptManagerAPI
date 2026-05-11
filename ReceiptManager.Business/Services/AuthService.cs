// ReceiptManager.Business/Services/AuthService.cs
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ReceiptManager.Domain.DTOs;
using ReceiptManager.Domain.Entities;
using ReceiptManager.Domain.Interfaces;

namespace ReceiptManager.Business.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly JwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<AppUser> userManager,
        JwtService jwtService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new InvalidOperationException("Bu email zaten kayıtlı.");

        var user = new AppUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return new AuthResponseDto(token, user.Email!, user.FullName, expiresAt);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("Email veya şifre hatalı.");

        var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isValid)
            throw new UnauthorizedAccessException("Email veya şifre hatalı.");

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return new AuthResponseDto(token, user.Email!, user.FullName, expiresAt);
    }

    public async Task<AuthResponseDto> GoogleLoginAsync(string idToken)
    {
        // Google token'ı doğrula
        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken,
            new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _configuration["Google:ClientId"] }
            });

        // Kullanıcı daha önce kayıtlı mı kontrol et
        var user = await _userManager.FindByEmailAsync(payload.Email);

        if (user == null)
        {
            // İlk Google girişinde otomatik kayıt
            user = new AppUser
            {
                FullName = payload.Name,
                Email = payload.Email,
                UserName = payload.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException(errors);
            }
        }

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return new AuthResponseDto(token, user.Email!, user.FullName, expiresAt);
    }
}