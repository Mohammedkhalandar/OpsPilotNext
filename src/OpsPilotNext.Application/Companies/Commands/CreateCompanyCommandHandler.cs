using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Application.Interfaces.Companies;
using OpsPilotNext.Domain.Companies;

namespace OpsPilotNext.Application.Companies.Commands;

public sealed class CreateCompanyCommandHandler
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCompanyCommandHandler(
        ICompanyRepository companyRepository,
        IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CreateCompanyCommand command,
        CancellationToken cancellationToken = default)
    {
        var company = new Company(
            command.Name,
            command.Description,
            command.Email,
            command.CreatedBy);

        await _companyRepository.AddAsync(
            company,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return company.Id;
    }
}