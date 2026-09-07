using OpsPilotNext.SharedKernel;

namespace OpsPilotNext.Domain.Companies;

public sealed class CompanyCreatedDomainEvent : DomainEvent
{
    public Guid CompanyId { get; }

    public string CompanyName { get; }

    public CompanyCreatedDomainEvent(Guid companyId, string companyName)
    {
        CompanyId = companyId;
        CompanyName = companyName;
    }
}