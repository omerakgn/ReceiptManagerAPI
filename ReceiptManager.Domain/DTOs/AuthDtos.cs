namespace ReceiptManager.Domain.DTOs;

public record RegisterDto(
    string FullName,
    string Email,
    string Password
);

public record LoginDto(
    string Email,
    string Password
);

public record AuthResponseDto(
    string Token,
    string Email,
    string? FullName,
    DateTime ExpiresAt
);

public record GoogleLoginDto(
    string IdToken // Google'dan gelen token
);