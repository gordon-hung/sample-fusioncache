using MediatR;

namespace SampleFusionCache.Application.Announcements.Publish;
public record PublishAnnouncementCommand(
	Guid Id,
	DateTime PublishedAt,
	DateTime? ExpiresAt = null) : IRequest;