namespace OpsPilotNext.Application.Interfaces.Authentication;

public interface IJwtTokenService
{
    string GenerateToken(
        Guid userId,
        string username,
        string email);
}