namespace OpsPilotNext.Application.Authentication.DTOs;

public sealed record AuthResponse(
    Guid UserId,
    string Username,
    string Email,
    string Token);