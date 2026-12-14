using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

public class ReplaceSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private const int STATE_FIRST_SELECT = 0;

	private const int STATE_SECOND_SELECT = 1;

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private MapChipData mapChipData_;

	private readonly Vector2D<int> startLocation_;

	private readonly Vector2D<int> endLocation_;

	[NotSerialized]
	private MapChipData mapChipData2_;

	private readonly Vector2D<int> startLocation2_;

	private readonly Vector2D<int> endLocation2_;

	[NotSerialized]
	private int frame_;

	[NotSerialized]
	private int dir_;

	[NotSerialized]
	private int state_;

	public ReplaceSystem(World world)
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

	private bool ReplaceChip(int xi, int yi)
	{
		return false;
	}

	public bool ReplaceChip(int xi, int yi, int dir, MapChipData mapChipData, IEnumerable<Vector2D<int>> range, bool constructStart, bool constructEnd)
	{
		return false;
	}

	private bool CheckPlace(IEnumerable<Vector2D<int>> range, bool firstSelect = false)
	{
		return false;
	}

	private bool CheckPlace(Vector2D<int> loc, bool firstSelect = false)
	{
		return false;
	}

	public bool CheckPlace(int xi, int yi, bool firstSelect = false)
	{
		return false;
	}

	private static bool CheckPlace(World world, Vector2D<int> loc, int dir, MapChipData mapChipData, bool firstSelect = false)
	{
		return false;
	}

	public static bool CheckPlace(World world, int xi, int yi, int dir, MapChipData mapChipData, bool firstSelect = false)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawButtons()
	{
	}

	private IEnumerable<Vector2D<int>> GetRange()
	{
		return null;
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

	private void DrawInRange(Graphics g, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawInRange(Graphics g, int xi, int yi, MapChipData mapchip, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawInCells(Graphics g, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private Vector2D<int> GetEndLocation()
	{
		return null;
	}

	private void SetMapChipData(MapChipData data)
	{
	}

	private MapChipData GetMapChipData()
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
