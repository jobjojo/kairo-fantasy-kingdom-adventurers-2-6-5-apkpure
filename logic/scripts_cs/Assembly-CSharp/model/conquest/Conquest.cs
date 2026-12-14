using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.conquest;

public abstract class Conquest : ISerializable
{
	public static class Type
	{
		public const int None = 0;

		public const int Dungeon = 1;

		public const int Boss = 2;
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateMembers_003Ed__43 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Conquest _003C_003E4__this;

		private List<long>.Enumerator _003C_003E7__wrap1;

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
		public _003CEnumerateMembers_003Ed__43(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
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

	public abstract int type { get; }

	public int id { get; set; }

	public int state { get; set; }

	public int townId { get; set; }

	public int level { get; set; }

	public int frame { get; set; }

	public int maxMembersNum { get; set; }

	public List<long> memberIds { get; set; }

	public List<int> friendIds { get; set; }

	public Entity town => null;

	public int membersNum => 0;

	public abstract int xi { get; }

	public abstract int yi { get; }

	[IteratorStateMachine(typeof(_003CEnumerateMembers_003Ed__43))]
	public IEnumerable<Entity> EnumerateMembers()
	{
		return null;
	}

	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}
}
