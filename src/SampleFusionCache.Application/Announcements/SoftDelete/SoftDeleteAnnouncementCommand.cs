using MediatR;

namespace SampleFusionCache.Application.Announcements.SoftDelete;
public record SoftDeleteAnnouncementCommand(Guid Id) : IRequest;
