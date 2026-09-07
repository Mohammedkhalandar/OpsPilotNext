using OpsPilotNext.Application.Interfaces.Companies;

namespace OpsPilotNext.Application.Companies.Queries;

public sealed class GetCompaniesQueryHandler
{
    private readonly ICompanyRepository _companyRepository;

    public GetCompaniesQueryHandler(
        ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<IReadOnlyList<Domain.Companies.Company>> Handle(
        GetCompaniesQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _companyRepository.GetAllAsync(
            cancellationToken);
    }
}