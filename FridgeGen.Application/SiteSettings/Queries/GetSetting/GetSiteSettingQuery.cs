using MediatR;

namespace FridgeGen.Application.SiteSettings.Queries.GetSetting;

public record GetSiteSettingQuery(string Key) : IRequest<string?>;
