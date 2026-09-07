using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Application.Interfaces.Companies;

namespace OpsPilotNext.Application.Companies.Commands;

public sealed class DeleteCompanyCommandHandler
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCompanyCommandHandler(
        ICompanyRepository companyRepository,
        IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        DeleteCompanyCommand command,
        CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (company is null)
        {
            return false;
        }

        _companyRepository.Remove(company);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}