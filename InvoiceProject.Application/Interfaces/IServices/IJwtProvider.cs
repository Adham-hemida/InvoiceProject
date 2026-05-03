using InvoiceProject.Domain.Entites;

namespace InvoiceProject.Application.Interfaces.IServices;
public interface IJwtProvider
{
	(string token, int expiresIn) GenerateJwtToken(ApplicationUser user, IEnumerable<string> roles);
	string? ValidateToken(string token);
}
