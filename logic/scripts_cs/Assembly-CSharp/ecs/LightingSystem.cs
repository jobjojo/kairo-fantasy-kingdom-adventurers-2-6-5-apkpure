using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class LightingSystem : BaseSystem, IInitSystem, ISystem, IDrawSystem, IDrawable
{
	private const int DURATION = 3600;

	public const int TIME_ZONE_COLOR_MAP = 0;

	public const int TIME_ZONE_COLOR_BG = 1;

	public const int TIME_ZONE_COLOR_END = 2;

	private static readonly int[][][] TIME_ZONE_COLORS;

	[NotSerialized]
	private static int[] colors_;

	static LightingSystem()
	{
	}

	public LightingSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public static int[] GetTimeZoneColors(int type)
	{
		return null;
	}

	public static int GetTimeZoneMapColor(int timeZone)
	{
		return 0;
	}

	private static int[] GetTimeZoneMapColors(int timeZone)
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
