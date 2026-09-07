namespace OpsPilotNext.Domain.Users;

public sealed class User
{
    public Guid Id { get; private set; }

    public string Username { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public string CreatedBy { get; private set; } = string.Empty;

    private User()
    {
    }

    public User(
        string username,
        string email,
        string passwordHash,
        string createdBy)
    {
        Id = Guid.NewGuid();

        Username = username;

        Email = email;

        PasswordHash = passwordHash;

        IsActive = true;

        CreatedAtUtc = DateTime.UtcNow;

        CreatedBy = createdBy;
    }
}