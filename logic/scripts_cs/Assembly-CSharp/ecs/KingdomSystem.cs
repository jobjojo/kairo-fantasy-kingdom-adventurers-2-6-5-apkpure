using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class KingdomSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private static Entity king_;

	public int stamina => 0;

	public ParameterComponent parameter => null;

	public int facilitiesCount => 0;

	public KingdomSystem(World world)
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

	public static bool IsRecruited(World world, JobData job)
	{
		return false;
	}

	public static bool IsRecruited(World world, JobGroupData jobGroup)
	{
		return false;
	}

	public static int GetMaxResidents(World world)
	{
		return 0;
	}

	public static int CountFacilities(World world, int mapChipDataId = -1)
	{
		return 0;
	}

	public static int CountResidnets(World world, bool includeFriend = true)
	{
		return 0;
	}

	public static ICollection<Entity> GetResidents(World world, bool includeFriend = true)
	{
		return null;
	}

	public static int CountRecruitedJobs(World world)
	{
		return 0;
	}

	public static int CountHouseowner(World world)
	{
		return 0;
	}

	public static int CountTreasureStock(World world)
	{
		return 0;
	}

	public static int CountItemStock(World world)
	{
		return 0;
	}

	public static int CountBuiltMapChip(World world, int mapChipDataId)
	{
		return 0;
	}

	public static int CountBuiltMapChipAll(World world)
	{
		return 0;
	}

	public static int CountResidentHasSkill(World world, int skillDataId)
	{
		return 0;
	}

	public static int CountResidentLowParameter(World world, int paramId, int lowRateThreshold)
	{
		return 0;
	}

	public static Entity GetKing(World world)
	{
		return null;
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
