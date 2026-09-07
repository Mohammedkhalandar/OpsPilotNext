namespace OpsPilotNext.Application.Interfaces.Authentication;

public interface IPasswordService
{
    string HashPassword(string password);

    bool VerifyPassword(string password, string passwordHash);
}