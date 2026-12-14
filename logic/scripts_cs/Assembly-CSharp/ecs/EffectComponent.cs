using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class EffectComponent : IComponent
{
	public const int TYPE_NORMAL = 0;

	public const int TYPE_DAMAGE_NUM = 1;

	public const int TYPE_TIME = 2;

	public const int TYPE_NUMBER = 3;

	public const int TYPE_LEVEL_UP = 4;

	public const int TYPE_JUMP_NUM = 5;

	public const int TYPE_WAREHOUSE_BALLOON = 6;

	public const int TYPE_COLLECT_STAMINA = 7;

	public const int TYPE_GET_POINT = 8;

	public const int TYPE_GET_EQUIP = 9;

	public const int TYPE_GET_FURNITURE = 10;

	public const int TYPE_HOWAN = 11;

	public const int TYPE_ATTACK_STR = 12;

	public const int TYPE_GET_ITEM = 13;

	public const int TYPE_GET_VALUABLE = 14;

	public const int TYPE_SKILL_BALLOON = 15;

	public const int TYPE_GET_SKILL = 16;

	public const int TYPE_TRAIL = 17;

	public const int TYPE_EQUIP_LEVEL_UP = 18;

	public const int TYPE_RECOVERY_NUM = 19;

	public const int TYPE_GET_JOB = 20;

	public const int TYPE_GET_COLLECTION = 21;

	public const int TYPE_AROUND_EFFECT = 22;

	[Bytes(1, 4)]
	public int type;

	public int value1;

	public int value2;

	public bool depth;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int maxFrame;

	public Entity parent;

	[Bytes(2, 4)]
	public int scale;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
