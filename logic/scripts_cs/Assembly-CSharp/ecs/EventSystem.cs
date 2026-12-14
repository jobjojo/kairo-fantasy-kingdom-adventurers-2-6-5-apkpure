using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class EventSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private const int EVENT_CHECK_EVERY_FRAME = 0;

	private const int EVENT_CHECK_END = 1;

	private List<int>[] checkingEventIds_;

	private int loopCounter_;

	public int[][] executableEventIds { get; private set; }

	public EventSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void CheckEvents(int checkType)
	{
	}

	private bool CheckEvent(int id)
	{
		return false;
	}
}
