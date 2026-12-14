using System.Collections.Generic;
using System.Collections.ObjectModel;
using game;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class VisitorSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	private const int SHIP_STATE_NONE = 0;

	private const int SHIP_STATE_ARRIVAL = 1;

	private const int SHIP_STATE_STAY = 2;

	private const int SHIP_STATE_DEPARTURE = 3;

	public int gateXi_;

	public int gateYi_;

	private List<Ship> ships_;

	[NotSerialized]
	private List<Entity> ports_;

	[NotSerialized]
	private int frame_;

	[NotSerialized]
	private Subset subset_;

	public ReadOnlyCollection<Ship> ships => null;

	public VisitorSystem(World world)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private void OnChangeMonth(int oldMonth, int newMonth)
	{
	}

	public IEnumerable<Entity> SearchStayingAdventurers(Entity town)
	{
		return null;
	}

	public IEnumerable<Entity> SearchStayingAdventurersInInn(Entity land)
	{
		return null;
	}

	public static void ReturnAdventurerToCountry(Entity adventurer, bool immediately = false)
	{
	}

	private int GetVisitorAppearIntervalFrame(Entity port)
	{
		return 0;
	}

	public static Pos GetGatePosition(Entity port)
	{
		return default;
	}

	public static bool IsPort(Entity e)
	{
		return false;
	}

	public bool IsShipStayingAtPort(Entity port)
	{
		return false;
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
