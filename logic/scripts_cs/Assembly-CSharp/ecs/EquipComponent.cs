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

public class EquipComponent : IComponent
{
	[CompilerGenerated]
	private sealed class _003CEnumerateEquip_003Ed__21 : IEnumerable<EquipData>, IEnumerable, IEnumerator<EquipData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private EquipData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public EquipComponent _003C_003E4__this;

		EquipData IEnumerator<EquipData>.Current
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
		public _003CEnumerateEquip_003Ed__21(int _003C_003E1__state)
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
		IEnumerator<EquipData> IEnumerable<EquipData>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public const int SLOT_WEAPON = 0;

	public const int SLOT_SHIELD = 1;

	public const int SLOT_HEAD = 2;

	public const int SLOT_BODY = 3;

	public const int SLOT_ACCESSORY = 4;

	public const int SLOT_END = 5;

	[Bytes(2, 1)]
	public int[] dataIds;

	public EquipData weapon => null;

	public EquipData shield => null;

	public EquipData head => null;

	public EquipData body => null;

	public EquipData accessory => null;

	public EquipData GetEquipData(int slot)
	{
		return null;
	}

	public void SetEquipData(int slot, int dataId, bool updStock = true)
	{
	}

	public void SetEquipEmpty(int slot)
	{
	}

	public int SlotOf(EquipData equip)
	{
		return 0;
	}

	[IteratorStateMachine(typeof(_003CEnumerateEquip_003Ed__21))]
	public IEnumerable<EquipData> EnumerateEquip()
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
