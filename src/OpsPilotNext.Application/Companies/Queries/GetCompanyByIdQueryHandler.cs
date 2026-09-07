using OpsPilotNext.Application.Interfaces.Companies;
using OpsPilotNext.Domain.Companies;

namespace OpsPilotNext.Application.Companies.Queries;

public sealed class GetCompanyByIdQueryHandler
{
    private readonly ICompanyRepository _companyRepository;

    public GetCompanyByIdQueryHandler(
        ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<Company?> Handle(
        GetCompanyByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _companyRepository.GetByIdAsync(
            query.Id,
            cancellationToken);
    }
}