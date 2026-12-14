using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SerializableCollections;

[Serializable]
public class SerializableLookup<TKey, TElement> : ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
{
	private class Grouping : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable
	{
		private readonly SerializableLookup<TKey, TElement> lookup;

		public TKey Key { get; private set; }

		public Grouping(SerializableLookup<TKey, TElement> lookup, TKey key)
		{
		}

		public IEnumerator<TElement> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private class LookupCollection : ICollection<TElement>, IEnumerable<TElement>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__12 : IEnumerator<TElement>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private TElement _003C_003E2__current;

			public LookupCollection _003C_003E4__this;

			private int _003Ci_003E5__2;

			TElement IEnumerator<TElement>.Current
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
			public _003CGetEnumerator_003Ed__12(int _003C_003E1__state)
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
		}

		private readonly SerializableLookup<TKey, TElement> lookup;

		private readonly int version;

		private readonly List<int> indexes;

		public int Count => 0;

		public bool IsReadOnly => false;

		public LookupCollection(SerializableLookup<TKey, TElement> lookup, TKey key)
		{
		}

		public void Add(TElement item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(TElement item)
		{
			return false;
		}

		public void CopyTo(TElement[] array, int arrayIndex)
		{
		}

		[IteratorStateMachine(typeof(SerializableLookup<, >.LookupCollection._003CGetEnumerator_003Ed__12))]
		public IEnumerator<TElement> GetEnumerator()
		{
			return null;
		}

		public bool Remove(TElement item)
		{
			return false;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private static class SR
	{
		public const string InvalidOperation_EnumFailedVersion = "InvalidOperation_EnumFailedVersion";

		public const string InvalidOperation_EnumOpCantHappen = "InvalidOperation_EnumOpCantHappen";

		public const string ArgumentOutOfRange_Index = "ArgumentOutOfRange_Index";

		public const string Argument_InvalidArrayType = "Argument_InvalidArrayType";

		public const string NotSupported_ValueCollectionSet = "NotSupported_ValueCollectionSet";

		public const string Arg_RankMultiDimNotSupported = "Arg_RankMultiDimNotSupported";

		public const string Arg_ArrayPlusOffTooSmall = "Arg_ArrayPlusOffTooSmall";

		public const string Arg_NonZeroLowerBound = "Arg_NonZeroLowerBound";

		public const string NotSupported_KeyCollectionSet = "NotSupported_KeyCollectionSet";

		public const string Arg_WrongType = "Arg_WrongType";

		public const string ArgumentOutOfRange_NeedNonNegNum = "ArgumentOutOfRange_NeedNonNegNum";

		public const string Arg_HTCapacityOverflow = "Arg_HTCapacityOverflow";

		public const string Argument_AddingDuplicate = "Argument_AddingDuplicate";

		public static string Format(string f, params object[] args)
		{
			return null;
		}
	}

	private static class HashHelpers
	{
		public static readonly int[] primes;

		public const int MaxPrimeArrayLength = 2146435069;

		public static int GetPrime(int min)
		{
			return 0;
		}

		public static int GetMinPrime()
		{
			return 0;
		}

		public static int ExpandPrime(int oldSize)
		{
			return 0;
		}
	}

	[CompilerGenerated]
	private sealed class _003CFindEntries_003Ed__20 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private TKey key;

		public TKey _003C_003E3__key;

		public SerializableLookup<TKey, TElement> _003C_003E4__this;

		private int _003ChashCode_003E5__2;

		private int _003Ci_003E5__3;

		int IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return 0;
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
		public _003CFindEntries_003Ed__20(int _003C_003E1__state)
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
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__27 : IEnumerator<IGrouping<TKey, TElement>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IGrouping<TKey, TElement> _003C_003E2__current;

		public SerializableLookup<TKey, TElement> _003C_003E4__this;

		private IEnumerator<TKey> _003C_003E7__wrap1;

		IGrouping<TKey, TElement> IEnumerator<IGrouping<TKey, TElement>>.Current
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
		public _003CGetEnumerator_003Ed__27(int _003C_003E1__state)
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

	[SerializeField]
	[HideInInspector]
	private int[] buckets;

	[SerializeField]
	[HideInInspector]
	private int count;

	[HideInInspector]
	[SerializeField]
	private int[] entriesHashCode;

	[SerializeField]
	[HideInInspector]
	private int[] entriesNext;

	[SerializeField]
	[HideInInspector]
	private TKey[] entriesKey;

	[HideInInspector]
	[SerializeField]
	private TElement[] entriesValue;

	private int version;

	public virtual IEqualityComparer<TKey> Comparer => null;

	public int Count => 0;

	public IEnumerable<TElement> this[TKey key] => null;

	protected SerializableLookup()
	{
	}

	protected SerializableLookup(int initialCapacity)
	{
	}

	private SerializableLookup(int staticCapacity, bool forceSize)
	{
	}

	public void Add(TKey key, TElement value)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(TKey key)
	{
		return false;
	}

	private int FindEntry(TKey key)
	{
		return 0;
	}

	[IteratorStateMachine(typeof(SerializableLookup<, >._003CFindEntries_003Ed__20))]
	private IEnumerable<int> FindEntries(TKey key)
	{
		return null;
	}

	private void Initialize(int capacity)
	{
	}

	private void Initialize(int capacity, bool forceSize)
	{
	}

	private void Insert(TKey key, TElement value)
	{
	}

	private void Resize()
	{
	}

	private void Resize(int newSize, bool forceNewHashCodes)
	{
	}

	public bool TryGetValue(TKey key, out TElement value)
	{
		value = default;
		return false;
	}

	[IteratorStateMachine(typeof(SerializableLookup<, >._003CGetEnumerator_003Ed__27))]
	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void TrimExcess()
	{
	}
}
