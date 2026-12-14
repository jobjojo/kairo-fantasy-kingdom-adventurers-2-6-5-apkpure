using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class DebugVisualizeSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	public const int DEBUG_DISP_ASTAR = 1;

	public const int DEBUG_DISP_NODE_COST = 2;

	public const int DEBUG_DISP_NODE_CONNECT = 4;

	public const int DEBUG_DISP_HUMAN_INFO = 8;

	public const int DEBUG_DISP_MAPCHIP_INFO = 16;

	public const int DEBUG_DISP_TOWN_AREA_INFO = 32;

	public const int DEBUG_DISP_FARM_INFO = 64;

	public const int DEBUG_DISP_BLOCK_INFO = 128;

	public const int DEBUG_DISP_CONSTRUCTION = 256;

	public const int DEBUG_DISP_MAP_CHIP_RECT = 512;

	public const int DEBUG_DISP_MATERIAL_INFO = 1024;

	public const int DEBUG_DISP_ENTITY_INFO = 2048;

	public const int DEBUG_DISP_TERRITORY_INFO = 4096;

	public const int DEBUG_DISP_MAP_MODIFY_INFO = 8192;

	public const int DEBUG_DISP_MAP_CHIP_COLOR_INFO = 16384;

	public const int DEBUG_DISP_CELL_INFO = 32768;

	public const int DEBUG_DISP_ANIMAL_INFO = 65536;

	public const int DEBUG_DISP_AREA_INFO = 131072;

	public const int DEBUG_DISP_ATTACK_NODE_CONNECT = 262144;

	public const int DEBUG_DISP_NATURE_INFO = 524288;

	public const int DEBUG_DISP_ATTACK_NODE_COST = 1048576;

	public const int DEBUG_DISP_PROJECTILE_INFO = 2097152;

	public const int DEBUG_DISP_ROUTE_INFO = 4194304;

	public const int DEBUG_DISP_AI_INFO = 8388608;

	public const int DEBUG_DISP_QUEUE = 16777216;

	public const int DEBUG_DISP_TRIGGER = 33554432;

	public const int DEBUG_DISP_TOWN_NATURE_INFO = 67108864;

	public const int DEBUG_DISP_AROUND_EFFECT_INFO = 134217728;

	private int mngValue_;

	private Subset humanSubset_;

	private int mapChipRectScale_;

	private int loopCounter_;

	private Entity focusEntity_;

	public DebugVisualizeSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public void EnableDebug(int flag)
	{
	}

	public void DisableDebug(int flag)
	{
	}

	public void SwitchDebug(int flag)
	{
	}

	public bool CheckDebug(int flag)
	{
		return false;
	}

	public void Reset()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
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

	private void DrawHumanInfo(Graphics g)
	{
	}

	private void DrawMapChipInfo(Graphics g)
	{
	}

	public void DrawNodeConnect(Graphics g)
	{
	}

	public void DrawNodeCost(Graphics g)
	{
	}

	private void DrawNodeInfo(Graphics g, int mode)
	{
	}

	private void DrawTownAreaInfo(Graphics g)
	{
	}

	private void DrawFarmInfo(Graphics g)
	{
	}

	private void DrawBlockInfo(Graphics g)
	{
	}

	private void DrawConstructionInfo(Graphics g)
	{
	}

	private void DrawMapChipRectInfo(Graphics g)
	{
	}

	public void DrawGatherableInfo(Graphics g)
	{
	}

	private void DrawEntityInfo(Graphics g)
	{
	}

	private void DrawTerritoryInfo(Graphics g)
	{
	}

	public void DrawMapModifyInfo(Graphics g)
	{
	}

	public void DrawMapChipColorInfo(Graphics g)
	{
	}

	public void DrawCellInfo(Graphics g)
	{
	}

	public void DrawAnimalInfo(Graphics g)
	{
	}

	public void DrawAreaInfo(Graphics g)
	{
	}

	public void DrawAttackNodeConnect(Graphics g)
	{
	}

	public void DrawNatureInfo(Graphics g)
	{
	}

	public void DrawAttackNodeCost(Graphics g)
	{
	}

	private void DrawParabola(Graphics g, Entity e, int frame, int maxFrame, int color, int lineWidth)
	{
	}

	public void DrawProjectileInfo(Graphics g)
	{
	}

	private void DrawRouteInfo(Graphics g)
	{
	}

	private void DrawAiInfo(Graphics g)
	{
	}

	private void DrawQueueInfo(Graphics g)
	{
	}

	private void DrawTriggerInfo(Graphics g)
	{
	}

	private void DrawTownNatureInfo(Graphics g)
	{
	}

	private void DrawAroundEffectInfo(Graphics g)
	{
	}

	public void DrawIsometricBox(Graphics g, float x, float y, float z, float w, float h)
	{
	}

	public static void DrawIsometricRect(Graphics g, float x, float y, float w, float h)
	{
	}

	public static void DrawCuboid(Graphics g, float x, float y, float z, float xl, float yl, float h)
	{
	}

	public void DrawVisualizeSystem(Graphics g)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnCameraTouchClick(Vector2D<int> touchPos)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
