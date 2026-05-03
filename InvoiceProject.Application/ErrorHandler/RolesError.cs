using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceProject.Application.ErrorHandler;
public static class RolesError
{
	public static readonly Error RoleNotFound =
		new("Role.Notfound", "Role not found", StatusCodes.Status404NotFound);

	public static readonly Error RoleDuplicated =
		new("Role.RoleDuplicated", "Role already exists", StatusCodes.Status409Conflict);
}