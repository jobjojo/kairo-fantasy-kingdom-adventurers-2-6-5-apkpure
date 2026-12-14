using java.io;
using kairo.unity.ecs;

namespace ecs;

public class MapHideSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public MapHideSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public static Entity CreateHideSmoke(World world, int xi, int yi, int areaState)
	{
		return null;
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
