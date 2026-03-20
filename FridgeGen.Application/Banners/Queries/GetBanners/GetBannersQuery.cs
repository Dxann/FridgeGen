using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Banners.Queries.GetBanners;

public record GetBannersQuery : IRequest<List<BannerDto>>;
