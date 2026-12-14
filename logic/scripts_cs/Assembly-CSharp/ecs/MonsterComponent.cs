using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MonsterComponent : IComponent
{
	public const int STATE_NONE = 0;

	public const int STATE_SLEEP = 1;

	public const int STATE_PATROL = 2;

	public const int STATE_BATTLE = 3;

	public const int STATE_ATTACK = 4;

	public const int STATE_IDLE = 5;

	public const int STATE_CARRIED = 6;

	public const int STATE_RECOVERY = 7;

	public static readonly string[] STATE_NAMES;

	public const int FLAG_KEPT = 1;

	public const int FLAG_BOSS = 2;

	public const int FLAG_AURA = 4;

	public const int FLAG_DASH = 8;

	public static readonly string[] FLAG_NAMES;

	[Bytes(2, 4)]
	public int dataId;

	[Bytes(2, 4)]
	public int rank;

	[Bytes(2, 4)]
	public int level;

	[Bytes(2, 4)]
	public int maxLevel;

	public int exp;

	[Bytes(2, 4)]
	public int elpasedFrames;

	public int flag;

	[NotSerialized]
	public long farmManageNum;

	public MonsterData data => null;

	public bool isBoss => false;

	public bool isAura => false;

	public int expMax => 0;

	public int expRate => 0;

	public bool Check(int bit)
	{
		return false;
	}

	public void On(int bit)
	{
	}

	public void Off(int bit)
	{
	}

	public int AddExp(int add)
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
