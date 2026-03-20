using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<List<CategoryDto>>;
