using MediatR;

namespace SampleFusionCache.Application.Announcements.Archive;
public record ArchiveAnnouncementCommand(Guid Id) : IRequest;