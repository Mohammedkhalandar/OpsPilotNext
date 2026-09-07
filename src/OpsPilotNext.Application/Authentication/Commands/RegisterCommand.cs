namespace OpsPilotNext.Application.Authentication.Commands;

public sealed record RegisterCommand(
    string Username,
    string Email,
    string Password);