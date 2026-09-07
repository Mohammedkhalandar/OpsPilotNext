namespace OpsPilotNext.SharedKernel;

public abstract class AuditableEntity : Entity
{
    public string? CreatedBy { get; private set; }

    public string? UpdatedBy { get; private set; }

    public void SetCreatedBy(string userId)
    {
        CreatedBy = userId;
    }

    public void SetUpdatedBy(string userId)
    {
        UpdatedBy = userId;
        MarkAsUpdated();
    }
}   