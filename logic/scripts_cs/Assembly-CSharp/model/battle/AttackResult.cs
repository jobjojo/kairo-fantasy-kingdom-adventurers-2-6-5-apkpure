using data;

namespace model.battle;

public struct AttackResult<T>
{
	public readonly T Attacker = default;

	public readonly T Receiver = default;

	public readonly bool Hit = false;

	public readonly bool Critical = false;

	public readonly int Damage = 0;

	public readonly SkillData Skill = null;

	public bool Miss => false;

	public AttackResult(T attacker, T receiver, bool hit, bool critical, int damage, SkillData skill)
	{
	}
}
