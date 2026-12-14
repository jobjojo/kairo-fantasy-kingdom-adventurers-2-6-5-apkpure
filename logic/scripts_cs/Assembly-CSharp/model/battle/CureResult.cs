using data;

namespace model.battle;

public struct CureResult<T>(T healer, T receiver, SkillData skill, int value)
{
	public readonly T Healer = default;

	public readonly T Receiver = default;

	public readonly SkillData Skill = null;

	public readonly int Value = 0;
}
