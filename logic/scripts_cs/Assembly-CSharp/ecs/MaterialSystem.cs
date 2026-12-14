using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

public class MaterialSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	[NotSerialized]
	private Subset drops_;

	[NotSerialized]
	private Subset natures_;

	[NotSerialized]
	private List<Entity> removals_;

	[NotSerialized]
	private int loopCounter_;

	public MaterialSystem(World world)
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

	private void UpdateGatherableStatus(Entity e)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static Entity SearchMaterial(World world, int xi, int yi, int paramId = -1, bool excludeInvisible = true)
	{
		return null;
	}

	public static bool CanGather(World world, Location loc)
	{
		return false;
	}

	public static bool CanGather(World world, int xi, int yi)
	{
		return false;
	}

	public static bool CanGather(Entity e)
	{
		return false;
	}

	public static bool HasNatureChild(Entity chip)
	{
		return false;
	}

	public static Entity GetNature(Entity chip)
	{
		return null;
	}

	public static bool IsNature(Entity e)
	{
		return false;
	}

	private void OnChangeMonth(int oldMonth, int newMonth)
	{
	}

	private static int GetParamId(Entity e)
	{
		return 0;
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
