using System.Collections.Generic;
using kairo.unity.ecs;

namespace data;

public struct ItemUsageResult(bool succeeded, int usedAmount, int failedEventId = -1, ICollection<Entity> residents = null)
{
	public readonly bool Succeeded = false;

	public readonly int UsedAmount = 0;

	public readonly int FailedEventId = 0;

	public readonly ICollection<Entity> Residents = null;
}
