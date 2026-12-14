using System;
using data;
using kairo.unity.ecs;

namespace ecs;

public class SetSkillEventArgs : EventArgs
{
	public readonly Entity Entity;

	public readonly SkillData SkillData;

	public SetSkillEventArgs(Entity entity, SkillData skillData)
	{
	}
}
