using System;
using System.Collections.Generic;
using data;
using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class ChipPlaceSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	public struct Rect : IEquatable<Rect>
	{
		public static readonly Rect Zero;

		public int X = 0;

		public int Y = 0;

		public int Width = 0;

		public int Height = 0;

		public int Left => 0;

		public int Top => 0;

		public int Right => 0;

		public int Bottom => 0;

		public Rect(int x, int y, int width, int height)
		{
		}

		public bool Contains(int x, int y)
		{
			return false;
		}

		public bool Equals(Rect other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public static bool operator ==(Rect l, Rect r)
		{
			return false;
		}

		public static bool operator !=(Rect l, Rect r)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private MapComponent map_;

	private MapChipData mapChipData_;

	private readonly Vector2D<int> startLocation_;

	private readonly Vector2D<int> endLocation_;

	private int frame_;

	private int dir_;

	private int currentChipsCount_;

	private int popupFrame_;

	private bool isRangeMode_;

	private bool isConfirmMode_;

	private int currentWarehousesNum_;

	private Entity specifiedLand_;

	private int loopCounter_;

	private KeyValuePair<Entity, bool>[] waypointFacilityStates_;

	public bool isConfirmMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ChipPlaceSystem(World world)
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

	private void UpdateEntranceDir()
	{
	}

	private void PayCost(int num, SubForm.PaidCostMethod paidCostMethod)
	{
	}

	public static void PayCost(int num, MapChipData chipData, SubForm.PaidCostMethod paidCostMethod)
	{
	}

	public static bool CheckCost(int num, MapChipData chipData, HouseData houseData = null, bool executesEvent = false)
	{
		return false;
	}

	public static bool CheckStock(int num, MapChipData chipData)
	{
		return false;
	}

	public static bool SubFacilityStock(int num, MapChipData chipData)
	{
		return false;
	}

	public static int GetRequiredStock(int num, MapChipData chipData)
	{
		return 0;
	}

	private bool PlaceChip(int xi, int yi)
	{
		return false;
	}

	public static bool PlaceChip(World world, int xi, int yi, int dir, MapChipData mapChipData, IEnumerable<Vector2D<int>> range, bool constructStart, bool constructEnd, bool animation = true, int overrideUnitWidth = -1, int overrideUnitHeight = -1, bool force = false, bool skipConstruction = false, bool rebuild = false, bool hide = false)
	{
		return false;
	}

	private static bool EvolveChip(World world, int xi, int yi, MapChipData destMapChipData)
	{
		return false;
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private int getConnectDir(int xi, int yi)
	{
		return 0;
	}

	private void ChangePlaceDir(Entity mapChip, int dir)
	{
	}

	private void PlaceFence(Entity e, int dir, int texId, int sebId)
	{
	}

	private bool bitCheck(int dir, int v)
	{
		return false;
	}

	private bool CheckPlace(IEnumerable<Vector2D<int>> range)
	{
		return false;
	}

	private bool CheckPlace(Vector2D<int> loc)
	{
		return false;
	}

	public bool CheckPlace(int xi, int yi)
	{
		return false;
	}

	public static bool CheckPlace(World world, int xi, int yi, int dir, MapChipData mapChipData, bool constructionEnd = false)
	{
		return false;
	}

	public static bool CheckPlace(World world, int xi, int yi, int dir, MapChipData mapChipData, Rect rect, bool constructionEnd = false)
	{
		return false;
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawStock(Graphics g, int x, int y)
	{
	}

	private void DrawHouseOwnerInfo(Graphics g, int x, int y)
	{
	}

	private void DrawPopup(Graphics g)
	{
	}

	public static void DrawPopup(Graphics g, World world, int xi, int yi, MapChipData mapChipData, int frame, bool isRangeMode)
	{
	}

	private void DrawButtons(Graphics g, int x, int y)
	{
	}

	public static void DrawButtons(Graphics g, int x, int y, bool placable, bool rotatable)
	{
	}

	private void DrawBuildInfo(Graphics g, int x, int y)
	{
	}

	public static int GetCurrentConstructMax()
	{
		return 0;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static void DrawInRange(Graphics g, World world, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawInRange(Graphics g, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawInCells(Graphics g, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private static void DrawInCells(Graphics g, World world, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private IEnumerable<Vector2D<int>> GetRange()
	{
		return null;
	}

	public void SetMapChipData(MapChipData mapChipData)
	{
	}

	public void SetSpecifiedLand(Entity landEntity)
	{
	}

	private void OnCameraTouch(Vector2D<int> pos)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnDropoff(Entity entity)
	{
	}

	public MapChipData GetMapChipData()
	{
		return null;
	}

	public static void DrawBallLine(Graphics g, int sx, int sy, int ex, int ey, int offX, int offY, int frame, int ballsNum = 0, int loopCounter = 0, int ballsNumRate = 100, bool fades = true)
	{
	}

	private static void DrawBallLines(Graphics g, int xi, int yi, IEnumerable<Entity> chips)
	{
	}

	private static void SetupWarehouse(Entity e, Vector2D<int> loc, int xi, int yi, int limitLevel)
	{
	}

	private void UpdateWaypointFacilityStatesCache()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
