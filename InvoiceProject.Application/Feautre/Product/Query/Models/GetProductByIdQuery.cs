using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Query.Models;
public record GetProductByIdQuery(Guid id):IRequest<Result<ProductResponse>>;