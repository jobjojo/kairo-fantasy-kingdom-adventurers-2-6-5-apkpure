using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using model.resident;

namespace ecs;

public class FamilySystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private const int MAX_CHILDREN_NUM = 2;

	public const int REQUIRED_FRIENDLY_VALUE_FOR_FIRST_BIRTH = 2000;

	public const int REQUIRED_FRIENDLY_VALUE_FOR_SECOND_BIRTH = 3000;

	[NotSerialized]
	private int createdFamiliesNum_;

	[NotSerialized]
	private Dictionary<FamilyId, Family> familyTable_;

	[NotSerialized]
	private List<Child> growingChildren_;

	public FamilySystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public void FixCouple(Entity resident)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void InsertMarriedSymbol(Entity e)
	{
	}

	private Family CreateFamily(Couple couple)
	{
		return null;
	}

	private Family CreateFamily(Couple couple, FamilyId id)
	{
		return null;
	}

	private void AddFamily(Family family)
	{
	}

	public void GiveBirth(Family family)
	{
	}

	private static int CalcChildRank(Family family)
	{
		return 0;
	}

	private static int CalcChildInitPotential(Family family)
	{
		return 0;
	}

	public static int GetAffinity(JobPairData jobPair)
	{
		return 0;
	}

	public static int ConvertAffinityToRank(int affinity)
	{
		return 0;
	}

	private static IEnumerable<int[]> EnumerateChildInitParamLevels(Family family, JobData job, int potential, int affinity)
	{
		return null;
	}

	private static JobData SearchPairJobForChild(Family family, int rank)
	{
		return null;
	}

	public static JobPairData SearchJobPair(Couple couple)
	{
		return null;
	}

	public static JobPairData SearchJobPair(JobData job1, JobData job2)
	{
		return null;
	}

	public static JobPairData SearchJobPair(JobGroupData jobGroup1, JobGroupData jobGroup2)
	{
		return null;
	}

	public void GrowToAdult(Child child, int jobGroupType)
	{
	}

	private int CalcSkillSlotNum(Child child, JobData childJob)
	{
		return 0;
	}

	public Family SearchFamilyInLand(Entity land)
	{
		return null;
	}

	public Family SearchFamilyOfResident(Entity resident)
	{
		return null;
	}

	public Family SearchFamily(FamilyId id)
	{
		return null;
	}

	public static bool IsChild(Entity resident)
	{
		return false;
	}

	public IEnumerable<Child> EnumerateAllChildren()
	{
		return null;
	}

	public static int CalcCostToGrownImmediately(Child child)
	{
		return 0;
	}

	public int CountAdultInDayCareCenter()
	{
		return 0;
	}

	public static bool CanGiveBirth(Family family)
	{
		return false;
	}

	public IEnumerable<Couple> EnumerateCouplesThatCanIncreaseFriendly()
	{
		return null;
	}

	public Couple SearchCoupleById(CoupleId id)
	{
		return null;
	}

	private void OnMarried(MarriedEventArgs args)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}
}
