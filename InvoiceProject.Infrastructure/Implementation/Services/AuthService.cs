using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Interfaces.IServices;
using InvoiceProject.Domain.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using InvoiceProject.Application.Contracts.Auth;
using InvoiceProject.Application.ErrorHandler;
using System.Security.Cryptography;
using Mapster;
using Microsoft.EntityFrameworkCore;
using InvoiceProject.Application.Abstractions.Consts;

namespace InvoiceProject.Infrastructure.Implementation.Services;
public class AuthService(UserManager<ApplicationUser> userManager,
	SignInManager<ApplicationUser> signInManager,
	IJwtProvider jwtProvider,
	ILogger<AuthService> logger) : IAuthService
{
	private readonly UserManager<ApplicationUser> _userManager = userManager;
	private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
	private readonly IJwtProvider _jwtProvider = jwtProvider;
	private readonly ILogger<AuthService> _logger = logger;
	private readonly int _refreshTokenExpirationDays = 14;

	public async Task<Result<AuthResponse>> GetTokenAsync(LoginRequest loginRequest, CancellationToken cancellationToken = default)
	{
		if (await _userManager.FindByEmailAsync(loginRequest.Email) is not { } user)
			return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

		if (user.IsDisabled)
			return Result.Failure<AuthResponse>(UserErrors.DisabledUser);

		var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, isPersistent: false, lockoutOnFailure: false);
		if (result.Succeeded)
		{
			var userRoles = await _userManager.GetRolesAsync(user);
			var (token, expiresIn) = _jwtProvider.GenerateJwtToken(user, userRoles);

			var refreshToken = GenerateRefreshToken();
			var refreshTokenExpiration = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);

			user.RefreshTokens.Add(new RefreshToken
			{
				Token = refreshToken,
				ExpiresOn = refreshTokenExpiration
			});

			await _userManager.UpdateAsync(user);
			var response = new AuthResponse(user.Id, user.Email, user.FirstName, user.LastName, token, expiresIn, refreshToken, refreshTokenExpiration);
			return Result.Success(response);
		}
		var error = result.IsNotAllowed
			? UserErrors.EmailNotConfirmed
			: result.IsLockedOut
			? UserErrors.LockedUser
			: UserErrors.InvalidCredentials;

		return Result.Failure<AuthResponse>(error);
	}

	public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
	{
		var emailExists = await _userManager.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);
		if (emailExists)
			return Result.Failure(UserErrors.DuplicatedEmail);

		var user = request.Adapt<ApplicationUser>();
		var result = await _userManager.CreateAsync(user, request.Password);
		if (result.Succeeded)
		{
			user.EmailConfirmed = true;
			await _userManager.AddToRoleAsync(user, DefaultRoles.Member);
			await _userManager.UpdateAsync(user);
			return Result.Success();
		}
		else
		{
			var error = result.Errors.First();
			return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
		}
	}

	private static string GenerateRefreshToken()
	{
		return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
	}
}
