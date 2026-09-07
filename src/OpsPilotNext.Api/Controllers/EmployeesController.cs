using Microsoft.AspNetCore.Mvc;
using OpsPilotNext.Application.Employees.Commands;
using OpsPilotNext.Application.Employees.Queries;
using Microsoft.AspNetCore.Authorization;

namespace OpsPilotNext.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly CreateEmployeeCommandHandler _createEmployeeCommandHandler;
    private readonly GetEmployeesQueryHandler _getEmployeesQueryHandler;
    private readonly GetEmployeeByIdQueryHandler _getEmployeeByIdQueryHandler;
    private readonly UpdateEmployeeCommandHandler _updateEmployeeCommandHandler;
    private readonly DeleteEmployeeCommandHandler _deleteEmployeeCommandHandler;
    private readonly ToggleEmployeeStatusCommandHandler _toggleEmployeeStatusCommandHandler;

    public EmployeesController(
        CreateEmployeeCommandHandler createEmployeeCommandHandler,
        GetEmployeesQueryHandler getEmployeesQueryHandler,
        GetEmployeeByIdQueryHandler getEmployeeByIdQueryHandler,
        UpdateEmployeeCommandHandler updateEmployeeCommandHandler,
        DeleteEmployeeCommandHandler deleteEmployeeCommandHandler,
        ToggleEmployeeStatusCommandHandler toggleEmployeeStatusCommandHandler)
    {
        _createEmployeeCommandHandler = createEmployeeCommandHandler;
        _getEmployeesQueryHandler = getEmployeesQueryHandler;
        _getEmployeeByIdQueryHandler = getEmployeeByIdQueryHandler;
        _updateEmployeeCommandHandler = updateEmployeeCommandHandler;
        _deleteEmployeeCommandHandler = deleteEmployeeCommandHandler;
        _toggleEmployeeStatusCommandHandler = toggleEmployeeStatusCommandHandler;
    }

    // POST: api/Employees
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var employeeId = await _createEmployeeCommandHandler.Handle(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = employeeId },
            new
            {
                id = employeeId,
                message = "Employee created successfully"
            });
    }

    // GET: api/Employees
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var employees = await _getEmployeesQueryHandler.Handle(
            new GetEmployeesQuery(),
            cancellationToken);

        return Ok(employees);
    }

    // GET: api/Employees/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var employee = await _getEmployeeByIdQueryHandler.Handle(
            new GetEmployeeByIdQuery(id),
            cancellationToken);

        if (employee is null)
        {
            return NotFound(new
            {
                message = "Employee not found"
            });
        }

        return Ok(employee);
    }

    // PUT: api/Employees/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest(new
            {
                message = "Route ID and request ID do not match"
            });
        }

        await _updateEmployeeCommandHandler.Handle(
            command,
            cancellationToken);

        return Ok(new
        {
            id,
            message = "Employee updated successfully"
        });
    }

    // DELETE: api/Employees/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _deleteEmployeeCommandHandler.Handle(
            new DeleteEmployeeCommand(id),
            cancellationToken);

        return Ok(new
        {
            id,
            message = "Employee deleted successfully"
        });
    }

    // PATCH: api/Employees/{id}/status
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ToggleStatus(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _toggleEmployeeStatusCommandHandler.Handle(
            new ToggleEmployeeStatusCommand(id),
            cancellationToken);

        return Ok(new
        {
            id,
            message = "Employee status updated successfully"
        });
    }
}