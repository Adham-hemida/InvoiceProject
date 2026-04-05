using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Command.Models;
public record UpdateProductCommand(Guid id,ProductRequest Request):IRequest<Result>;
