using SampleFusionCache.SharedKernel;

namespace SampleFusionCache.Domain.Announcements;
public record AnnouncementCacheDomainEvent(Guid Id, AnnouncementStatus Status) : IDomainEvent
{
	public DateTimeOffset OccurredOn => DateTimeOffset.UtcNow;
}
