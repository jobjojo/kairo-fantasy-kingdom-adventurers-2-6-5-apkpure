using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class GaugeComponent : IComponent
{
	public const int TYPE_SATISFACTIOM = 0;

	public const int TYPE_TIME = 1;

	public const int TYPE_INVEST = 2;

	public const int TYPE_RECOVERY = 3;

	public const int TYPE_EXP = 4;

	public const int TYPE_STAMINA = 5;

	public const int TYPE_EQUIP_EXP = 6;

	public const int DISP_TIME_BUFF = 15;

	public const int FLAG_PARAMETER = 1;

	public const int FLAG_LINKAGE = 2;

	public static readonly int[][] DEFUALT_OFFSET;

	[Bytes(1, 4)]
	public int gaugeType;

	public int fromPt;

	public int toPt;

	public int maxPt;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int frameMax;

	[Bytes(2, 4)]
	public int offX;

	[Bytes(2, 4)]
	public int offY;

	[Bytes(2, 4)]
	public int offZ;

	public int flag;

	public int option;

	public int option2;

	public Entity parent;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
