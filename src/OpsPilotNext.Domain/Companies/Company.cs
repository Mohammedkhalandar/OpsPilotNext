namespace OpsPilotNext.Domain.Companies;

public sealed class Company
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public string? Email { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public string? CreatedBy { get; private set; }

    public string? UpdatedBy { get; private set; }

    public Company(
        string name,
        string? description,
        string? email,
        string? createdBy)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Email = email;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void Update(
        string name,
        string? description,
        string? email,
        string? updatedBy)
    {
        Name = name;
        Description = description;
        Email = email;
        UpdatedBy = updatedBy;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ToggleStatus()
    {
        IsActive = !IsActive;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}