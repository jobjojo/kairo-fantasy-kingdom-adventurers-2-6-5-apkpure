using System.Collections.Generic;
using data;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class ChipReplaceSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private MapComponent map_;

	private Entity srcFacility_;

	private readonly Vector2D<int> endLocation_;

	private int dir_;

	private int popupFrame_;

	public Entity SrcFacility => null;

	private MapChipData mapChipData => null;

	public ChipReplaceSystem(World world)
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

	private bool PlaceChip()
	{
		return false;
	}

	public void SetSrcFacility(Entity facility)
	{
	}

	private IEnumerable<Vector2D<int>> GetRange()
	{
		return null;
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

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnCameraTouch(Vector2D<int> pos)
	{
	}

	private bool CheckPlace()
	{
		return false;
	}

	private bool CheckPlace(IEnumerable<Vector2D<int>> range)
	{
		return false;
	}

	public bool CheckPlace(int xi, int yi)
	{
		return false;
	}

	public static bool CheckPlace(World world, int xi, int yi, int dir, MapChipData mapChipData)
	{
		return false;
	}

	public static bool CanReplace(Entity e)
	{
		return false;
	}
}
