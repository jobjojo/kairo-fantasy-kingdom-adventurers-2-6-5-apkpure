using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class GuerrillaSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	[NotSerialized]
	private Entity wairoDungeon_;

	[NotSerialized]
	private int loopCounter_;

	public Entity wairoDungeon => null;

	public GuerrillaSystem(World world)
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

	private void DestroyWairoDungeon(Entity wairoDungeon)
	{
	}

	private void PlaceWairoDungeon(GuerrillaData data)
	{
	}

	private void UpdateWairoDungeon()
	{
	}

	private Entity SearchWairoDungeon()
	{
		return null;
	}

	private Location[] SearchWairoDungeonPlaceableLocations(GuerrillaData guerrillaData)
	{
		return null;
	}

	public GuerrillaData SearchGuerrillaData()
	{
		return null;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void OnChangeMonth(int oldMonth, int newMonth)
	{
	}

	public void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	public void PlaceWairoDungeonDebug()
	{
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
