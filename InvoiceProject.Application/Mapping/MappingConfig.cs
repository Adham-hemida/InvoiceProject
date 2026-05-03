using InvoiceProject.Application.Contracts.Auth;
using InvoiceProject.Domain.Entites;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceProject.Application.Mapping;
public class MappingConfig : IRegister
{
	public void Register(TypeAdapterConfig config)
	{

		config.NewConfig<RegisterRequest, ApplicationUser>()
			.Map(dest => dest.UserName, src => src.Email);
	}
}
