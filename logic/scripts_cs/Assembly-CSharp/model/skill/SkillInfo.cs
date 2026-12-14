using data;

namespace model.skill;

public struct SkillInfo
{
	public readonly int DataId = 0;

	public readonly int InvocationLevel = 0;

	public static SkillInfo Null;

	public SkillData Data => null;

	public bool IsNull => false;

	public SkillInfo(int dataId, int invocationLevel)
	{
	}
}
