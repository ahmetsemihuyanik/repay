namespace Common.DTOs.Identity;

public record RegisterRequest(string FullName, string Email, string Phone, string Password);

public record LoginRequest(string EmailOrPhone, string Password);

public record VerifyOtpRequest(Guid UserId, string Code);

public record UpdateProfileRequest(Guid UserId, string FullName, string Email, string Phone);

public record AuthResponse(Guid UserId, string FullName, string Email, bool IsVerified, string Token);
