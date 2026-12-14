using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MonsterSystem : BaseSystem, IInitSystem, ISystem
{
	private struct MonsterInFarm
	{
		public long entityId;

		public MonsterComponent monsterCmp;

		public ParameterComponent parameterCmp;

		public SkillComponent skillCmp;
	}

	[NotSerialized]
	private Subset allyMonsterSet_;

	[NotSerialized]
	private List<MonsterInFarm> monstersInFarm_;

	public int farmMaxCapacity => 0;

	public Entity[] allyMonsters => null;

	public int allyMonstersNum => 0;

	public int freeCapacity => 0;

	public int monstersNumInFarm => 0;

	public bool isMonsterFarmFull => false;

	public bool hasMonsterFarmVacancy => false;

	private bool isMonsterFarmAvailable => false;

	public bool CanExpandMonsterFarmMaxCapacity => false;

	public MonsterSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public List<Entity> GetMonstersInFarm()
	{
		return null;
	}

	public bool AddMonsterToFarmAndDestroy(Entity monster)
	{
		return false;
	}

	public void RemoveMonsterFromFarm(Entity monster)
	{
	}

	public void RecoverMonsterFromFarm(Entity farmMonster)
	{
	}

	public void UpdateMonsterFromFarm(Entity farmMonster)
	{
	}

	public Entity RestoreMonsterEntity(Entity farmMonster, Entity room = null)
	{
		return null;
	}

	private Entity MakeTemplateEntity(MonsterInFarm monster)
	{
		return null;
	}

	public static void UpdateMonsterParameter(Entity monster)
	{
	}

	public static void LevelUpMonster(Entity entity)
	{
	}

	public bool ExpandMonsterFarmMaxCapacity()
	{
		return false;
	}

	private void OnCellChange(Entity e, int oldCellKey)
	{
	}

	private void OnMonsterDown(Entity e, Entity attacker)
	{
	}

	public void OnMonsterDefeated(MonsterData monsterData)
	{
	}

	public static IEnumerable<Entity> SearchAllyMonstersInHouse(Entity owner)
	{
		return null;
	}

	public static bool IsThereAllyMonsterInHouse(Entity owner)
	{
		return false;
	}

	public static Entity GetMonsterLivingTown(Entity monster)
	{
		return null;
	}

	public static bool IsLivingInTown(Entity monster, Entity town)
	{
		return false;
	}

	public IEnumerable<Entity> SearchAllyMonstersInTown(Entity town)
	{
		return null;
	}

	public static int CalcInitAllyMonsterMaxLevel(int rank)
	{
		return 0;
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
