using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.resident;

public class Child : ISerializable
{
	public const int STATE_GROWING = 0;

	public const int STATE_GROWN = 1;

	public const int STATE_WAITING = 2;

	public const int STATE_LIVE_IN_TOWN = 3;

	public const int STATE_GONE = 4;

	public const int AGE_GROUP_CHILD = 0;

	public const int AGE_GROUP_ADULT = 1;

	public const int AGE_GROUP_NONE = 2;

	public const int JOB_GROUP_TYPE_FATHER = 0;

	public const int JOB_GROUP_TYPE_MOTHER = 1;

	public const int JOB_GROUP_TYPE_PAIR = 2;

	public const int JOB_GROUP_TYPE_END = 3;

	public FamilyId FamilyId;

	public string Name;

	public int State;

	public int Gender;

	public int AgeGroup;

	public int JobRank;

	public long GrowthFinishTimeMillis;

	public int InitPotentialLevel;

	public int[] JobGroupIds;

	public int[][][] InitParamLevels;

	public Parent Father;

	public Parent Mother;

	public Entity Entity;

	public Entity BabyBed;

	public bool IsInDayCareCenter => false;

	public long RemainingGrowthTimeSeconds => 0L;

	public long RemainingGrowthTimeMillis => 0L;

	public Child()
	{
	}

	public Child(FamilyId familyId, int jobRank)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void SerializeExtra(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void DeserializeExtra(InputStream stream)
	{
	}
}
