using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class FacilitySystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	private const int HIDE_SELECTED_FACILITY_BUTTON_TIME_FRAMES = 60;

	[NotSerialized]
	private Subset facilitiesSet_;

	[NotSerialized]
	private Entity selectFacility_;

	[NotSerialized]
	private int selectButtonCounter_;

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private bool isTouchedFriendBedButton_;

	public FacilitySystem(World world)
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

	private void DrawSelectedFacilityButton(Graphics g)
	{
	}

	private void DrawFacilityButton(Graphics g, int resId, int sebId, int frame, int buttonId, Entity e, Action<int, int> drawContent = null, int offsetY = -16, bool drawsAllCells = false)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private void OnCameraTouchClick(Vector2D<int> pos)
	{
	}

	public HashSet<Entity> GetFacilityList()
	{
		return null;
	}

	private static bool CanLevelUp(Entity facilityEntity)
	{
		return false;
	}

	public static void UpdateAndRecoveryFacilityMaxHp(Entity facility)
	{
	}

	public static bool LevelUp(Entity facility)
	{
		return false;
	}

	public static bool UseLvupItems(Entity facility)
	{
		return false;
	}

	public static bool CheckLvupItems(Entity facility)
	{
		return false;
	}

	private Entity GetFacilityFromButton(TouchComponent c)
	{
		return null;
	}

	private void InviteFriend(Entity friendBed)
	{
	}

	public static int GetUserDirection(MapChipData mapChipData, int facilityDir)
	{
		return 0;
	}

	public static int GetUserDirection(Entity facility)
	{
		return 0;
	}

	public static Vector3 GetUserPosition(Entity facility, int dir = -1)
	{
		return default;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
