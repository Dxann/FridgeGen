using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Products.Queries.GetProducts;

public record GetProductsQuery(string? Search = null) : IRequest<List<ProductDto>>;
