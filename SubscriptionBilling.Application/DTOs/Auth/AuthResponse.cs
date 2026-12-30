namespace SubscriptionBilling.Application.DTOs.Auth;
public record AuthResponse(string Token, DateTime ExpiresAtUtc, string Email, string Role);