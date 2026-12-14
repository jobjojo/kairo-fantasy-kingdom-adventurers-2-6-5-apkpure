using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class FacilityComponent : IComponent
{
	public class AroundEffectCache
	{
		public Dictionary<int, int> ValueTable;
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateAssignedStaffs_003Ed__56 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FacilityComponent _003C_003E4__this;

		private Entity[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		Entity IEnumerator<Entity>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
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
		public _003CEnumerateAssignedStaffs_003Ed__56(int _003C_003E1__state)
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
		IEnumerator<Entity> IEnumerable<Entity>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public const int FLAG_LOCK = 1;

	public const int FLAG_UPGRADING = 2;

	public const int FLAG_RECOVERING = 4;

	public const int FLAG_USE_COUNT_LOCK = 8;

	public const int FLAG_CHILD_GROWING = 16;

	[Bytes(2, 4)]
	public int dataId;

	public long upgradeFinishTimeMillis;

	public long recoveryFinishTimeMillis;

	public Entity belongTown;

	public Entity parent;

	public int flag;

	public Entity[] staffs;

	[NotSerialized]
	public AroundEffectCache[] aroundEffects_;

	public FacilityData data => null;

	public bool isUpgrading => false;

	public bool isRecovering => false;

	public long remainingUpgradeTimeSeconds => 0L;

	public long remainingUpgradeTimeMillis => 0L;

	public long remainingRecoveryTimeSeconds => 0L;

	public long remainingRecoveryTimeMillis => 0L;

	public bool isIndependence => false;

	public int level => 0;

	public bool isReachedLimitLevel => false;

	public int limitLevel => 0;

	public int maxLevel => 0;

	public bool isAvailable => false;

	public EventData hintEvent => null;

	public bool isUseCountLocked => false;

	public bool Check(int bit)
	{
		return false;
	}

	public void FlagOn(int bit)
	{
	}

	public void FlagOff(int bit)
	{
	}

	public Entity GetFirstStaff()
	{
		return null;
	}

	public int GetAssignedStaffsNum()
	{
		return 0;
	}

	public bool IsAssigned(Entity staff)
	{
		return false;
	}

	public int IndexOf(Entity staff)
	{
		return 0;
	}

	public int GetEmptyStaffIndex()
	{
		return 0;
	}

	public bool HasEmptyStaffSlot()
	{
		return false;
	}

	public int AssignStaff(Entity staff)
	{
		return 0;
	}

	public int UnassignStaff(Entity staff)
	{
		return 0;
	}

	public void UnassignAllStaffs()
	{
	}

	[IteratorStateMachine(typeof(_003CEnumerateAssignedStaffs_003Ed__56))]
	public IEnumerable<Entity> EnumerateAssignedStaffs()
	{
		return null;
	}

	public bool AnyStaff()
	{
		return false;
	}

	public bool NotAnyStaff()
	{
		return false;
	}

	public int GetRecoveryRate(int paramId)
	{
		return 0;
	}

	public int GetBonusParamExp(int paramId)
	{
		return 0;
	}

	public FacilityData.BonusParam[] GetAvailableBonusParams(int level)
	{
		return null;
	}

	public FacilityData.BonusParam[] GetAvailableBonusParams()
	{
		return null;
	}

	public bool HasBonusParam(int paramId)
	{
		return false;
	}

	public int GetAttackPriority()
	{
		return 0;
	}

	public int GetAroundEffectValue(int category, int type = -1)
	{
		return 0;
	}

	public void AddAroundEffect(FacilityData.AroundEffect effect)
	{
	}

	public void RemoveAroundEffect(FacilityData.AroundEffect effect)
	{
	}

	public void ClearAroundEffects()
	{
	}

	public int GetOffsetX(int dir, int rotation)
	{
		return 0;
	}

	public int GetOffsetY(int dir, int rotation)
	{
		return 0;
	}

	public int GetOffsetZ(int dir, int rotation)
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
