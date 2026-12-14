using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class EggComponent : IComponent
{
	[Bytes(2, 4)]
	public int dataId;

	[Bytes(2, 4)]
	public int monsterDataId;

	[Bytes(2, 4)]
	public int rank;

	[Bytes(2, 4)]
	public int level;

	public int exp;

	public int itemChargeNum;

	public long hatchTimeMillis;

	public EggData data => null;

	public MonsterData monsterData => null;

	public bool isGrowing => false;

	public long remainingHatchTimeMillis => 0L;

	public long remainingHatchTimeSeconds => 0L;

	public int maxLevel => 0;

	public int maxItemChargeNum => 0;

	public int remainingItemChargeNum => 0;

	public int expMax => 0;

	public int expWhenChargeToMonster => 0;

	public void AddExp(int add)
	{
	}

	public void TimeSaving(long subTimeMillis)
	{
	}

	public void AddChargeItem(int amount)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
