using System.Collections.Generic;
using data;
using ext.util;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

public class LandPlaceSystem : BaseCursorSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	public const int MODE_NEW_LAND = 0;

	public const int MODE_REPLACE = 1;

	private int createdLandsNum_;

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private List<Vector2D<int>> cellLocations_;

	[NotSerialized]
	private int frame_;

	[NotSerialized]
	private int width_;

	[NotSerialized]
	private int height_;

	[NotSerialized]
	private int mode_;

	[NotSerialized]
	private Entity srcLand_;

	[NotSerialized]
	private MapChipData mapChipData_;

	public LandPlaceSystem(World world)
		: base(null)
	{
	}

	public override void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public static void StartLandConstruction(World world, Entity landEntity, HouseData houseData)
	{
	}

	private bool PlaceLand(int mode, List<Vector2D<int>> cellLocations)
	{
		return false;
	}

	private bool PlaceLand()
	{
		return false;
	}

	public void Place(MapChipData mapChipData, int xi, int yi, int mode, bool subsStock)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawButtons(Graphics g, int x, int y)
	{
	}

	private void DrawBuildInfo(Graphics g, int x, int y)
	{
	}

	private void DrawStock(Graphics g, int x, int y)
	{
	}

	private void DrawPopup(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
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

	public void SetLandSize(int width, int height)
	{
	}

	public void SetMapChipData(MapChipData chipData)
	{
	}

	public void SetMode(int mode)
	{
	}

	public void SetSrcLand(Entity land)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	protected override void OnCursorCellChange(Vector2D<int> oldLoc, Vector2D<int> newLoc)
	{
	}

	private void UpdateCellLocations()
	{
	}

	protected override Rect GetDragRect()
	{
		return null;
	}

	public static void AttachOwner(World world, Entity landEntity, Entity owner)
	{
	}

	public static void DetachOwner(Entity landEntity)
	{
	}

	public static void AddLodger(Entity landEntity, Entity lodger)
	{
	}

	public static void RemoveLodger(Entity landEntity, Entity lodger)
	{
	}

	public static void SwapResidents(World world, Entity landEntity, Entity dstResidentEntity)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
