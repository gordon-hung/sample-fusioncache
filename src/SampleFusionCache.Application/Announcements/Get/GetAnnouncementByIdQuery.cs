using MediatR;

namespace SampleFusionCache.Application.Announcements.Get;
public record GetAnnouncementByIdQuery(Guid Id) : IRequest<AnnouncementDto?>;
