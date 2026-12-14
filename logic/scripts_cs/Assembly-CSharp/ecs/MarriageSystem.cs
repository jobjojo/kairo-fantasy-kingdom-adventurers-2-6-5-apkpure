using kairo.unity.ecs;
using model.resident;

namespace ecs;

public class MarriageSystem : BaseSystem
{
	public MarriageSystem(World world)
		: base(null)
	{
	}

	public static bool CanMarry(Couple couple)
	{
		return false;
	}

	public static void Marry(Couple couple)
	{
	}

	public static bool IsMarried(Entity resident)
	{
		return false;
	}

	public static int CalcMarriageDiaCost(Couple couple)
	{
		return 0;
	}
}
