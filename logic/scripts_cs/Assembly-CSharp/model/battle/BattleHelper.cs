using data;
using kairo.unity.ecs;
using model.conquest;

namespace model.battle;

public static class BattleHelper
{
	public static int CalcAttackIntervalFrame(int agility)
	{
		return 0;
	}

	public static int CalcDamage(int attackerAttack, int receiverDefense)
	{
		return 0;
	}

	public static int CalcHitRate(int attackerDexterity, int receiverAgility, int receiverLuck)
	{
		return 0;
	}

	public static int CalcHit(int dexterity)
	{
		return 0;
	}

	public static int CalcEvasion(int agility, int luck)
	{
		return 0;
	}

	public static int CalcCriticalRate(int luck)
	{
		return 0;
	}

	public static AttackResult<GameObject> Attack(GameObject attacker, GameObject receiver, AttackType type)
	{
		return default;
	}

	public static int CalcCriticalRate(GameObject attacker)
	{
		return 0;
	}

	public static int CalcCriticalRate(Entity attacker)
	{
		return 0;
	}

	public static int CalcHitRate(GameObject attacker, GameObject receiver)
	{
		return 0;
	}

	public static int CalcHitRate(Entity attacker, Entity receiver)
	{
		return 0;
	}

	private static int AttackTypeToParamId(AttackType type)
	{
		return 0;
	}

	public static bool LotCritical(GameObject attacker)
	{
		return false;
	}

	public static bool LotCritical(Entity attacker)
	{
		return false;
	}

	public static bool LotHit(GameObject attacker, GameObject receiver)
	{
		return false;
	}

	public static bool LotHit(Entity attacker, Entity receiver)
	{
		return false;
	}

	public static int CalcDamage(bool critical, GameObject attacker, GameObject receiver, AttackType type)
	{
		return 0;
	}

	public static int CalcDamage(bool critical, Entity attacker, Entity receiver, AttackType type)
	{
		return 0;
	}

	private static int CalcMonsterIntelligence(Entity monster)
	{
		return 0;
	}

	public static AttackResult<Entity> Attack(Entity attacker, Entity receiver, SkillData skill = null)
	{
		return default;
	}

	public static bool IsGoodMatchAttribute(GameObject attacker)
	{
		return false;
	}

	public static bool IsGoodMatchAttribute(Entity attacker)
	{
		return false;
	}

	public static CureResult<Entity> Cure(Entity healer, Entity receiver, SkillData skill)
	{
		return default;
	}

	public static void Buff(Entity user, Entity opponent, SkillData skill)
	{
	}

	private static Entity CreateAttackStrEffect(Entity e, int frame)
	{
		return null;
	}

	private static int CalcBuffAccuracy(Entity user, Entity opponent, SkillData skill)
	{
		return 0;
	}

	private static int CalcBuffTurnNum(Entity user)
	{
		return 0;
	}

	private static bool CanDamage(Entity attacker, Entity receiver, SkillData skill)
	{
		return false;
	}

	private static bool CanBuff(Entity user, Entity opponent, SkillData skill)
	{
		return false;
	}

	public static void DamageEntitiesOnCell(int xi, int yi, Entity attacker, SkillData skill)
	{
	}

	public static void BuffEntitiesOnCell(int xi, int yi, Entity user, SkillData skill)
	{
	}

	public static void ProcessProjectileImpact(Entity e, bool enabledAttackToHuman)
	{
	}

	public static void ProcessAttackEffect(AttackResult<Entity> r)
	{
	}
}
