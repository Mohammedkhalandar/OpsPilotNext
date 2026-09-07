namespace OpsPilotNext.Domain.Employees;

public sealed class Employee
{
    public Guid Id { get; private set; }

    public Guid CompanyId { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string Email { get; private set; }

    public string? Phone { get; private set; }

    public string? JobTitle { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public string? CreatedBy { get; private set; }

    public string? UpdatedBy { get; private set; }

    public Employee(
        Guid companyId,
        string firstName,
        string lastName,
        string email,
        string? phone,
        string? jobTitle,
        string? createdBy)
    {
        Id = Guid.NewGuid();
        CompanyId = companyId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        JobTitle = jobTitle;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void Update(
        string firstName,
        string lastName,
        string email,
        string? phone,
        string? jobTitle,
        string? updatedBy)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        JobTitle = jobTitle;
        UpdatedBy = updatedBy;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ToggleStatus()
    {
        IsActive = !IsActive;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}