using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ExpSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private class ExpAddRequest
	{
		public readonly long EntityId;

		public readonly int AddExp;

		public ExpAddRequest(long entityId, int addExp)
		{
		}
	}

	public const int EXP_GAUGE_SHOW_FRAMES = 60;

	[NotSerialized]
	private Dictionary<int, List<ExpAddRequest>> expAddRequestTable_;

	public ExpSystem(World world)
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

	public static void LevelUp(Entity entity, int paramId)
	{
	}

	public static int CalcGainExp(Entity e, int exp)
	{
		return 0;
	}

	private void OnGetExp(GetExpEventArgs args)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
