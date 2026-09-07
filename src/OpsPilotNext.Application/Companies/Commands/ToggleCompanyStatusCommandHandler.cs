using OpsPilotNext.Application.Interfaces;
using OpsPilotNext.Application.Interfaces.Companies;

namespace OpsPilotNext.Application.Companies.Commands;

public sealed class ToggleCompanyStatusCommandHandler
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ToggleCompanyStatusCommandHandler(
        ICompanyRepository companyRepository,
        IUnitOfWork unitOfWork)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        ToggleCompanyStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (company is null)
        {
            return false;
        }

        company.ToggleStatus();

        _companyRepository.Update(company);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}