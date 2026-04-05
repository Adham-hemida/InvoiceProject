using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Query.Models;
public record GetAllProductsQuery():IRequest<Result<IEnumerable<ProductResponse>>>;
