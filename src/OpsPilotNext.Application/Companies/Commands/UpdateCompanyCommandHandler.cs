using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Application.Interfaces.Companies;

namespace OpsPilotNext.Application.Companies.Commands;

public sealed class UpdateCompanyCommandHandler
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCompanyCommandHandler(
        ICompanyRepository companyRepository,
        IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        UpdateCompanyCommand command,
        CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (company is null)
        {
            return false;
        }

        company.Update(
            command.Name,
            command.Description,
            command.Email,
            command.UpdatedBy);

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}