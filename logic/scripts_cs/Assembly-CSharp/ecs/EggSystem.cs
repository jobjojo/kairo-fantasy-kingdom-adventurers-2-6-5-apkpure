using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;
using parameter;

namespace ecs;

public class EggSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	[NotSerialized]
	private Subset subset_;

	public EggSystem(World world)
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

	public bool Hatch(Entity egg, bool destroyEgg = false)
	{
		return false;
	}

	public Entity PopEggFromWarehouse(Entity warehouse, Entity egg)
	{
		return null;
	}

	public IEnumerable<Entity> SearchEggsInWarehouse(Entity town)
	{
		return null;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawRemainingHatchTime(Graphics g, Entity egg)
	{
	}

	private void OnDropEgg(Entity egg)
	{
	}

	public static int HatchCategoryToParamId(int hatchCategory)
	{
		return 0;
	}

	public static Parameter GetEggHatchCategoryParameter(Entity egg, MonsterData monsterData)
	{
		return null;
	}

	public static BornPossibility DecideBornPossibility(Entity egg, MonsterData monsterData)
	{
		return BornPossibility.Low;
	}

	public static int GetBornRate(BornPossibility possibility)
	{
		return 0;
	}

	public static bool CanBeCandidate(Entity egg, MonsterData monsterData)
	{
		return false;
	}

	public static BornMonsterCandidate[] ChooseBornMonsterCandidates(Entity egg)
	{
		return null;
	}

	public static int LotBornMonster(Entity egg)
	{
		return 0;
	}

	public static string BornPossibilityToString(BornPossibility possibility)
	{
		return null;
	}

	public int CountEggsInWarehouse(Entity town)
	{
		return 0;
	}

	public static bool CanMonsterMaxLevelUp(Entity egg, Entity monster)
	{
		return false;
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
