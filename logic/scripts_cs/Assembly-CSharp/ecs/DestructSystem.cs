using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class DestructSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private struct ConditionOfTownHallDestruciton
	{
		public string Text { get; } = null;

		public bool IsMet { get; } = false;

		public ConditionOfTownHallDestruciton(string text, bool isMet)
		{
		}
	}

	private static Dictionary<int, ConditionOfTownHallDestruciton[]> conditionsOfTownHallDestrucitonTable_;

	private MapComponent map_;

	private MapChipData mapChipData_;

	private readonly Vector2D<int> startLocation_;

	private readonly Vector2D<int> endLocation_;

	private readonly Vector2D<int> orzStartLocation_;

	private int frame_;

	private int dir_;

	private int popupFrame_;

	private bool isRangeMode_;

	private Entity oldUnderChip_;

	public bool isRangeMode => false;

	public DestructSystem(World world)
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

	private static ConditionOfTownHallDestruciton[] UpdateConditionsOfTownHallDestruction(Entity townHall)
	{
		return null;
	}

	private static ConditionOfTownHallDestruciton[] CreateConditionsOfTownHallDestruction(Entity townHall)
	{
		return null;
	}

	private static bool CanDestructTownHall(Entity townHall)
	{
		return false;
	}

	public static bool CheckDestruct(World world, int xi, int yi, MapChipData mapChipData, bool isRangeMode = false, bool toast = false, bool byAttack = false)
	{
		return false;
	}

	private bool CheckDestruct(World world, int xi, int yi, bool toast = false)
	{
		return false;
	}

	private static bool DestructChip(Entity chip, bool addStock = true, bool smoke = true, bool playSe = true)
	{
		return false;
	}

	private static void RemoveOrDestroyChildren(Entity parent)
	{
	}

	public static bool DestructChip(World world, int xi, int yi, IEnumerable<Vector2D<int>> range, bool smoke = true, bool playSe = true, bool rangeMode = false, bool addStock = true, bool building = true, bool byAttack = false)
	{
		return false;
	}

	private bool DestructChip(int xi, int yi, bool addStock = true)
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

	public static void DrawButtons(Graphics g, int x, int y, bool destructable)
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

	private void DrawInRange(Graphics g, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawInCells(Graphics g, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawConditionsOfTownHallDestruction(Graphics g, int x, int y, Entity townHall)
	{
	}

	private void OnCameraTouch(Vector2D<int> pos)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private IEnumerable<Vector2D<int>> GetRange()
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
