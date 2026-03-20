using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Profiles.Queries.GetProfile;

public record GetProfileQuery(string UserName, Guid? CurrentUserId) : IRequest<ProfileDto?>;
