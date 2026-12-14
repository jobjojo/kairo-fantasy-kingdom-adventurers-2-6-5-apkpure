using kairo.unity.ecs;

namespace model.skill;

public struct SkillTarget
{
	public readonly Entity Target = null;

	public readonly SkillInfo Info = default;

	public static SkillTarget Null;

	public bool IsNull => false;

	public SkillTarget(Entity target, SkillInfo info)
	{
	}
}
