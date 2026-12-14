using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class AreaSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	private const int HIDE_BALLOON_FRAME = 60;

	[NotSerialized]
	private Entity touchedHide_;

	[NotSerialized]
	private int frame_;

	[NotSerialized]
	private int loopCounter_;

	public int areaRowsNum => 0;

	public int areaColsNum => 0;

	public int areasNum => 0;

	public AreaSystem(World world)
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

	public Index AreaIndexOfContains(int xi, int yi)
	{
		return default;
	}

	public Location AreaIndexToLocation(Index index)
	{
		return default;
	}

	private bool IsOutOfAreaRange(Index areaIndex)
	{
		return false;
	}

	public Entity GetArea(int xi, int yi)
	{
		return null;
	}

	public Entity GetArea(Index areaIndex)
	{
		return null;
	}

	public Entity GetArea(AreaData data)
	{
		return null;
	}

	private int GetAreaState(Entity area)
	{
		return 0;
	}

	public int GetAreaState(int xi, int yi)
	{
		return 0;
	}

	public int GetAreaState(AreaData data)
	{
		return 0;
	}

	private void SetAreaState(int state, Entity area)
	{
	}

	private void SetAreaState(int xi, int yi, int state)
	{
	}

	private void SetAreaState(Index areaIndex, int state)
	{
	}

	public Index? GetAreaIndex(Entity area)
	{
		return null;
	}

	public bool ToPlayable(int areaGroup)
	{
		return false;
	}

	public bool ToPlayable(AreaData data)
	{
		return false;
	}

	public bool ToPlayable(Entity area)
	{
		return false;
	}

	public bool OpenArea(Entity area)
	{
		return false;
	}

	public bool OpenArea(int xi, int yi)
	{
		return false;
	}

	public bool OpenArea(int dataId)
	{
		return false;
	}

	public static bool ToTerritory(World world, int xi, int yi, int animFrame = 0)
	{
		return false;
	}

	public bool CloseArea(int dataId)
	{
		return false;
	}

	public bool CloseArea(Entity area)
	{
		return false;
	}

	public bool CompleteArea(int dataId, bool showEvent = true)
	{
		return false;
	}

	public bool CompleteArea(Index areaIndex, Entity human, bool showEvent = true)
	{
		return false;
	}

	public int CountAreaStateOf(int state)
	{
		return 0;
	}

	public int CountExploredArea()
	{
		return 0;
	}

	public int CalcPeaceRate()
	{
		return 0;
	}

	public int GetPeaceRaiseRatePerArea()
	{
		return 0;
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnCameraTouchClick(Vector2D<int> pos)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	public static void LaunchTownExpStar(World world, int xi, int yi, int exp, Entity human)
	{
	}

	public void AddParameterToHideSmoke(Entity hideSmoke)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
