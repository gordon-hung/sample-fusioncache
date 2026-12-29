namespace SampleFusionCache.SharedKernel;
public interface IDomainEvent
{
	DateTimeOffset OccurredOn { get; }
}
