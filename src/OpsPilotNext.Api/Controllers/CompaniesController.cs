using Microsoft.AspNetCore.Mvc;
using OpsPilotNext.Application.Companies.Commands;
using OpsPilotNext.Application.Companies.Queries;
using Microsoft.AspNetCore.Authorization;

namespace OpsPilotNext.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompaniesController : ControllerBase
{
    private readonly CreateCompanyCommandHandler _createCompanyCommandHandler;
    private readonly GetCompaniesQueryHandler _getCompaniesQueryHandler;
    private readonly GetCompanyByIdQueryHandler _getCompanyByIdQueryHandler;
    private readonly UpdateCompanyCommandHandler _updateCompanyCommandHandler;
    private readonly DeleteCompanyCommandHandler _deleteCompanyCommandHandler;
    private readonly ToggleCompanyStatusCommandHandler _toggleCompanyStatusCommandHandler;

    public CompaniesController(
        CreateCompanyCommandHandler createCompanyCommandHandler,
        GetCompaniesQueryHandler getCompaniesQueryHandler,
        GetCompanyByIdQueryHandler getCompanyByIdQueryHandler,
        UpdateCompanyCommandHandler updateCompanyCommandHandler,
        DeleteCompanyCommandHandler deleteCompanyCommandHandler,
        ToggleCompanyStatusCommandHandler toggleCompanyStatusCommandHandler)
    {
        _createCompanyCommandHandler = createCompanyCommandHandler;
        _getCompaniesQueryHandler = getCompaniesQueryHandler;
        _getCompanyByIdQueryHandler = getCompanyByIdQueryHandler;
        _updateCompanyCommandHandler = updateCompanyCommandHandler;
        _deleteCompanyCommandHandler = deleteCompanyCommandHandler;
        _toggleCompanyStatusCommandHandler = toggleCompanyStatusCommandHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCompanyCommand command,
        CancellationToken cancellationToken)
    {
        var companyId = await _createCompanyCommandHandler.Handle(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = companyId },
            new
            {
                id = companyId,
                message = "Company created successfully"
            });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var companies = await _getCompaniesQueryHandler.Handle(
            new GetCompaniesQuery(),
            cancellationToken);

        return Ok(companies);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var company = await _getCompanyByIdQueryHandler.Handle(
            new GetCompanyByIdQuery(id),
            cancellationToken);

        if (company is null)
        {
            return NotFound(new
            {
                message = "Company not found"
            });
        }

        return Ok(company);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateCompanyCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new
            {
                message = "Company ID in the URL does not match the request body."
            });
        }

        var updated = await _updateCompanyCommandHandler.Handle(
            command,
            cancellationToken);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Company not found"
            });
        }

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _deleteCompanyCommandHandler.Handle(
            new DeleteCompanyCommand(id),
            cancellationToken);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Company not found"
            });
        }

        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ToggleStatus(
        Guid id,
        CancellationToken cancellationToken)
    {
        var updated = await _toggleCompanyStatusCommandHandler.Handle(
            new ToggleCompanyStatusCommand(id),
            cancellationToken);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Company not found"
            });
        }

        return NoContent();
    }
}  