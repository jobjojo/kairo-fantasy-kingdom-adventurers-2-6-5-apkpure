using System;
using data;
using kairo.unity.ecs;

namespace ecs;

public class RemovedSkillEventArgs : EventArgs
{
	public readonly Entity Entity;

	public readonly SkillData SkillData;

	public RemovedSkillEventArgs(Entity entity, SkillData skillData)
	{
	}
}
