using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;
using model.skill;

namespace ecs;

public class SkillSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	[CompilerGenerated]
	private sealed class _003CGetLineAttackLocations_003Ed__24 : IEnumerable<Location>, IEnumerable, IEnumerator<Location>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Location _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Entity user;

		public Entity _003C_003E3__user;

		private SkillData skill;

		public SkillData _003C_003E3__skill;

		private int _003Ci_003E5__2;

		Location IEnumerator<Location>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetLineAttackLocations_003Ed__24(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Location> IEnumerable<Location>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private int loopCounter_;

	public SkillSystem(World world)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private static Entity GetEntityInSkillRange(Entity user, SkillData skill, Func<Entity, bool> predicate)
	{
		return null;
	}

	private static Entity GetAllyInSkillRange(Entity user, SkillData skill, Func<Entity, bool> predicate)
	{
		return null;
	}

	private static Entity GetEnemyInSkillRange(Entity user, SkillData skill, Func<Entity, bool> predicate)
	{
		return null;
	}

	private static IEnumerable<SkillTarget> EnumerateAvailableResurrectionSkill(Entity user, IEnumerable<SkillInfo> enoughMpSkills)
	{
		return null;
	}

	private static IEnumerable<SkillTarget> EnumerateAvailableRecoverySkill(Entity user, IEnumerable<SkillInfo> enoughMpSkills)
	{
		return null;
	}

	private static IEnumerable<SkillTarget> EnumerateAvailableAttackSkill(Entity user, IEnumerable<SkillInfo> enoughMpSkills)
	{
		return null;
	}

	public static int GetInvocationRate(SkillInfo skill)
	{
		return 0;
	}

	public static List<SkillTarget> ChooseSkillCandidates(Entity user)
	{
		return null;
	}

	public static bool DecideToUseSkill(SkillInfo skill)
	{
		return false;
	}

	public static SkillTarget ChooseSkillByInvocationLevel(List<SkillTarget> skills)
	{
		return default;
	}

	public static Entity CreateSkillBalloon(Entity e, SkillData skill)
	{
		return null;
	}

	public static bool CanUseSkill(Entity user, Entity opponent, SkillData skill, bool consumesMp = true)
	{
		return false;
	}

	private static Entity CreateSkillEffect(World world, int xi, int yi, SkillData skill)
	{
		return null;
	}

	private static void PlaySkillSe(SkillData skill, Entity user)
	{
	}

	public static void UseSkill(Entity user, Entity opponent, SkillData skill, int countNow = 0, int takenDamage = 0)
	{
	}

	public static IEnumerable<Location> GetRangeAttackLocations(Entity user, SkillData skill)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetLineAttackLocations_003Ed__24))]
	public static IEnumerable<Location> GetLineAttackLocations(Entity user, SkillData skill)
	{
		return null;
	}

	public static void FireProjectile(Entity user, Vector3 targetPosition, SkillData skill)
	{
	}

	public static bool UseActivitySkillIfSatisfyConditions(Entity user, int type, Action<SkillData> use)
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
