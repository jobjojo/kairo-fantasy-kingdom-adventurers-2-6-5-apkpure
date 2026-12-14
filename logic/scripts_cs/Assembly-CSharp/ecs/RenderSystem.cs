using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class RenderSystem : BaseSystem, IInitSystem, ISystem, ILateUpdateSystem
{
	public enum ViewType
	{
		Isometric = 0,
		Side = 1
	}

	public delegate int CalcDepth(int x, int y, int z, int xi, int yi, int mapWidth, int extraDepth, int add);

	private const int UI_RENDER_DEPTH = 9999999;

	public static int extraDepthRate_;

	private MapComponent map_;

	private int[] displayLayers_;

	public CalcDepth calcDepth { get; set; }

	public ViewType viewType { get; set; }

	public int offsetY { get; set; }

	public RenderSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsLateUpdate()
	{
		return false;
	}

	public void LateUpdate()
	{
	}

	public void InsertZSortObject(Entity e)
	{
	}

	public Pos ToScreenPos(float x, float y, float z, bool offsetsByCamera = true)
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
