using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class EnemyBaseSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem, IPausable
{
	private const int MAX_ATTACK_ENEMIES = 128;

	private const int DUNGEON_GENERATION_INTERVAL = 100;

	private int frame_;

	private bool attacked_;

	private List<Entity> enemyBases_;

	private List<Entity> attackEnemies_;

	[NotSerialized]
	private int frame2_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private bool showsAttackEnemyNumBox_;

	public int dungeonsCount => 0;

	public bool IsAttacking => false;

	private IEnumerable<Entity> dungeons => null;

	private IEnumerable<Entity> enemyGenerators => null;

	public EnemyBaseSystem(World world)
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

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawAttackEnemiesNumBox(Graphics g, int num, int x, int y)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static void DrawLevelBox(Graphics g, int level, int x, int y)
	{
	}

	private void GenerateMonster()
	{
	}

	private void GenerateMonsterFromEnemyGenerators()
	{
	}

	private void CreateMonster(Entity source)
	{
	}

	private void CleanEnemyBases()
	{
	}

	private void CleanAttackEnemies()
	{
	}

	private void AttackTown()
	{
	}

	public void Attack(Entity e)
	{
	}

	private void GenerateDungeon()
	{
	}

	public static bool CanPlaceDungeon(World world, int xi, int yi, params int[] excludeMapChipCategories)
	{
		return false;
	}

	public void AnnihilateAttackEnemies()
	{
	}

	public Entity ChooseMonster(int xi, int yi, int range)
	{
		return null;
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnMonsterDown(Entity e, Entity attacker)
	{
	}

	private void OnChangeHour(int oldHour, int newHour)
	{
	}

	private void OnChangeMonth(int oldMonth, int newMonth)
	{
	}

	private void OnTownAttack(Entity town)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	private void DropItem(Entity e)
	{
	}

	public static Entity DropTreasure(Entity e)
	{
		return null;
	}

	public MonsterData ChooseMonsterData(int xi, int yi, int type, bool forZoo = false)
	{
		return null;
	}

	public bool IsAttackTiming()
	{
		return false;
	}

	public void GenerateDungeonDebug()
	{
	}

	public bool IsTownBeingAttacked(Entity town)
	{
		return false;
	}

	public Entity GetDungeon(int index, bool includeWairo)
	{
		return null;
	}

	public IEnumerable<Entity> EnumerateDungeons(bool includeWairo)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
