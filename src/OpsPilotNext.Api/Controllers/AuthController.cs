using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using OpsPilotNext.Application.Interfaces.Authentication;
using OpsPilotNext.Domain.Users;
using OpsPilotNext.Infrastructure.Persistence;

namespace OpsPilotNext.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IPasswordService _passwordService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(
        ApplicationDbContext dbContext,
        IPasswordService passwordService,
        IJwtTokenService jwtTokenService)
    {
        _dbContext = dbContext;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
    }

    // --------------------------------------------------
    // REGISTER
    // --------------------------------------------------

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        // Check username
        var usernameExists = await _dbContext.Users
            .AnyAsync(
                x => x.Username == request.Username,
                cancellationToken);

        if (usernameExists)
        {
            return Conflict(new
            {
                message = "Username already exists"
            });
        }

        // Check email
        var emailExists = await _dbContext.Users
            .AnyAsync(
                x => x.Email == request.Email,
                cancellationToken);

        if (emailExists)
        {
            return Conflict(new
            {
                message = "Email already exists"
            });
        }

        // Hash password
        var passwordHash =
            _passwordService.HashPassword(request.Password);

        // Create user
        var user = new User(
            request.Username,
            request.Email,
            passwordHash,
            request.Username);

        _dbContext.Users.Add(user);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return StatusCode(201, new
        {
            id = user.Id,
            username = user.Username,
            email = user.Email,
            message = "User registered successfully"
        });
    }

    // --------------------------------------------------
    // LOGIN
    // --------------------------------------------------

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(
                x => x.Email == request.Email,
                cancellationToken);

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password"
            });
        }

        if (!user.IsActive)
        {
            return Unauthorized(new
            {
                message = "User account is inactive"
            });
        }

        var passwordValid =
            _passwordService.VerifyPassword(
                request.Password,
                user.PasswordHash);

        if (!passwordValid)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password"
            });
        }

        var token = _jwtTokenService.GenerateToken(
            user.Id,
            user.Username,
            user.Email);

        return Ok(new
        {
            token,
            user = new
            {
                id = user.Id,
                username = user.Username,
                email = user.Email
            }
        });
    }

    // --------------------------------------------------
    // TEST
    // --------------------------------------------------

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new
        {
            message = "Authentication API is working"
        });
    }
}

// --------------------------------------------------
// Request Models
// --------------------------------------------------

public sealed record RegisterRequest(
    string Username,
    string Email,
    string Password);

public sealed record LoginRequest(
    string Email,
    string Password);