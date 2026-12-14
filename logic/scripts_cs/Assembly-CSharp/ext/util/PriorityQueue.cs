using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace ext.util;

public class PriorityQueue<T> : IEnumerable<T>, IEnumerable
{
	private class Comparer : IComparer<T>
	{
		private readonly Comparison<T> comparison;

		public Comparer(Comparison<T> comparison)
		{
		}

		public int Compare(T x, T y)
		{
			return 0;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__20 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		public PriorityQueue<T> _003C_003E4__this;

		private List<T>.Enumerator _003C_003E7__wrap1;

		T IEnumerator<T>.Current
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
		public _003CGetEnumerator_003Ed__20(int _003C_003E1__state)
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
	}

	private static StringBuilder sb_;

	private List<T> heap_;

	private IComparer<T> comparer_;

	public int Count => 0;

	public PriorityQueue()
	{
	}

	public PriorityQueue(int capacity)
	{
	}

	public PriorityQueue(IComparer<T> comparer)
	{
	}

	public PriorityQueue(Comparison<T> comparison)
	{
	}

	public PriorityQueue(int capacity, IComparer<T> comparer)
	{
	}

	public void Clear()
	{
	}

	public void Enqueue(T item)
	{
	}

	public T Dequeue()
	{
		return default;
	}

	public void Update(T item)
	{
	}

	private void CascadeUp(T item, int startIndex)
	{
	}

	private void CascadeDown(T item, int startIndex)
	{
	}

	private int IndexOf(T item)
	{
		return 0;
	}

	public T Peek()
	{
		return default;
	}

	public bool Contains(Func<T, bool> predicate)
	{
		return false;
	}

	[IteratorStateMachine(typeof(PriorityQueue<>._003CGetEnumerator_003Ed__20))]
	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
