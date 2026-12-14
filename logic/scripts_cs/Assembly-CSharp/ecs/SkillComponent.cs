using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using model.skill;

namespace ecs;

public class SkillComponent : IComponent
{
	public enum ReasonOfCannotSetSkill
	{
		None = 0,
		OutOfSlotRange = 1,
		SkillDataIdDuplicated = 2,
		SkillTypeDuplicated = 3,
		JobGroupLimited = 4,
		UsingForWork = 5
	}

	public struct ResultOfSetSkill(bool can, ReasonOfCannotSetSkill reason = ReasonOfCannotSetSkill.None)
	{
		public bool Can = false;

		public ReasonOfCannotSetSkill Reason = ReasonOfCannotSetSkill.None;
	}

	[Bytes(1, 4)]
	public int maxSlotNum;

	public List<int> dataIds;

	public List<int> invocationLevels;

	public List<InvokingSkill> invokingSkills;

	public int usingSlotNum => 0;

	public SkillData GetSkillAt(int index)
	{
		return null;
	}

	public ResultOfSetSkill CanSetSkill(int index, int skillId, Entity e)
	{
		return default;
	}

	public ResultOfSetSkill SetSkillAt(int index, int skillId, Entity e, bool force = false, bool changeStock = true)
	{
		return default;
	}

	public ResultOfSetSkill RemoveSkillAt(int index, Entity e, bool force = false)
	{
		return default;
	}

	public void RemoveAllSkills(Entity e, bool force = false)
	{
	}

	public bool ExtendSlot(int num, int max = 9)
	{
		return false;
	}

	public bool CanExtendSlot(int num, int max = 9)
	{
		return false;
	}

	public int GetInvocationLevelAt(int index)
	{
		return 0;
	}

	public int GetInvocationLevelOf(SkillData skill)
	{
		return 0;
	}

	public void SetInvocationLevelAt(int index, int invocationLevel)
	{
	}

	public IEnumerable<SkillData> SearchSkills(Func<int, bool> predicate)
	{
		return null;
	}

	public IEnumerable<SkillData> SearchSkills(Func<SkillData, bool> predicate)
	{
		return null;
	}

	public bool HasSkill(Func<SkillData, bool> predicate)
	{
		return false;
	}

	public IEnumerable<SkillData> EnumerateAllHaveSkills()
	{
		return null;
	}

	public SkillData SearchSkillIdOf(int skillDataId)
	{
		return null;
	}

	public bool HasSkillIdOf(int skillDataId)
	{
		return false;
	}

	public SkillData SearchSkillCategoryOf(int category)
	{
		return null;
	}

	public IEnumerable<SkillData> SearchSkillsCategoriesOf(params int[] categories)
	{
		return null;
	}

	public bool HasSkillCategoryOf(int category)
	{
		return false;
	}

	public SkillData SearchSkillTypeOf(int type)
	{
		return null;
	}

	public IEnumerable<SkillData> SearchSkillsTypesOf(params int[] types)
	{
		return null;
	}

	public bool HasSkillTypeOf(int type)
	{
		return false;
	}

	public bool HasSkillsTypesOf(params int[] types)
	{
		return false;
	}

	public SkillData ChooseSkillByInvocationLevel(Entity user, Entity opponent)
	{
		return null;
	}

	public IEnumerable<SkillData> EnumerateInvokingSkills()
	{
		return null;
	}

	public bool IsInvoking(SkillData skill)
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
