using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Command.Models;
public record AddProductCommand(string Name,string Code,decimal UnitPrice,int StockQuantity) : IRequest<Result<ProductResponse>>;
