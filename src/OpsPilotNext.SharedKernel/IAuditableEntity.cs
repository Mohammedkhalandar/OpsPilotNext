namespace OpsPilotNext.SharedKernel;

public interface IAuditableEntity
{
    string? CreatedBy { get; }

    string? UpdatedBy { get; }
}