using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace SerializableCollections;

[Serializable]
public class SerializableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection
{
	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable, IDictionaryEnumerator
	{
		private SerializableDictionary<TKey, TValue> dictionary = null;

		private int version = 0;

		private int index = 0;

		private KeyValuePair<TKey, TValue> current = default;

		private int getEnumeratorRetType = 0;

		internal const int DictEntry = 1;

		internal const int KeyValuePair = 2;

		public KeyValuePair<TKey, TValue> Current => default;

		object IEnumerator.Current => null;

		DictionaryEntry IDictionaryEnumerator.Entry => default;

		object IDictionaryEnumerator.Key => null;

		object IDictionaryEnumerator.Value => null;

		internal Enumerator(SerializableDictionary<TKey, TValue> dictionary, int getEnumeratorRetType)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Dispose()
		{
		}

		void IEnumerator.Reset()
		{
		}
	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView<, >))]
	public sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection
	{
		public struct Enumerator : IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private SerializableDictionary<TKey, TValue> dictionary = null;

			private int index = 0;

			private int version = 0;

			private TKey currentKey = default;

			public TKey Current => default;

			object IEnumerator.Current => null;

			internal Enumerator(SerializableDictionary<TKey, TValue> dictionary)
			{
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			void IEnumerator.Reset()
			{
			}
		}

		private SerializableDictionary<TKey, TValue> dictionary;

		public int Count => 0;

		bool ICollection<TKey>.IsReadOnly => false;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		public KeyCollection(SerializableDictionary<TKey, TValue> dictionary)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		public void CopyTo(TKey[] array, int index)
		{
		}

		void ICollection<TKey>.Add(TKey item)
		{
		}

		void ICollection<TKey>.Clear()
		{
		}

		bool ICollection<TKey>.Contains(TKey item)
		{
			return false;
		}

		bool ICollection<TKey>.Remove(TKey item)
		{
			return false;
		}

		IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}
	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView<, >))]
	public sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection
	{
		public struct Enumerator : IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private SerializableDictionary<TKey, TValue> dictionary = null;

			private int index = 0;

			private int version = 0;

			private TValue currentValue = default;

			public TValue Current => default;

			object IEnumerator.Current => null;

			internal Enumerator(SerializableDictionary<TKey, TValue> dictionary)
			{
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			void IEnumerator.Reset()
			{
			}
		}

		private SerializableDictionary<TKey, TValue> dictionary;

		public int Count => 0;

		bool ICollection<TValue>.IsReadOnly => false;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		public ValueCollection(SerializableDictionary<TKey, TValue> dictionary)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		public void CopyTo(TValue[] array, int index)
		{
		}

		void ICollection<TValue>.Add(TValue item)
		{
		}

		bool ICollection<TValue>.Remove(TValue item)
		{
			return false;
		}

		void ICollection<TValue>.Clear()
		{
		}

		bool ICollection<TValue>.Contains(TValue item)
		{
			return false;
		}

		IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		void ICollection.CopyTo(Array array, int index)
		{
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

	[HideInInspector]
	[SerializeField]
	private int[] buckets;

	[SerializeField]
	[HideInInspector]
	private int count;

	[SerializeField]
	[HideInInspector]
	private int[] entriesHashCode;

	[SerializeField]
	[HideInInspector]
	private int[] entriesNext;

	[HideInInspector]
	[SerializeField]
	private TKey[] entriesKey;

	[SerializeField]
	[HideInInspector]
	private TValue[] entriesValue;

	[HideInInspector]
	[SerializeField]
	private int freeCount;

	[SerializeField]
	[HideInInspector]
	private int freeList;

	private int version;

	private KeyCollection keys;

	private ValueCollection values;

	private object _syncRoot;

	public virtual IEqualityComparer<TKey> Comparer => null;

	public int Count => 0;

	public KeyCollection Keys => null;

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

	public ValueCollection Values => null;

	ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

	public TValue this[TKey key]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	bool IDictionary.IsFixedSize => false;

	bool IDictionary.IsReadOnly => false;

	ICollection IDictionary.Keys => null;

	ICollection IDictionary.Values => null;

	object IDictionary.this[object key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected SerializableDictionary()
	{
	}

	protected SerializableDictionary(int initialCapacity)
	{
	}

	private SerializableDictionary(int staticCapacity, bool forceSize)
	{
	}

	public void Add(TKey key, TValue value)
	{
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
	{
		return false;
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
	{
		return false;
	}

	public void Clear()
	{
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool ContainsValue(TValue value)
	{
		return false;
	}

	private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return null;
	}

	private int FindEntry(TKey key)
	{
		return 0;
	}

	private void Initialize(int capacity)
	{
	}

	private void Initialize(int capacity, bool forceSize)
	{
	}

	private void Insert(TKey key, TValue value, bool add)
	{
	}

	private void Resize()
	{
	}

	private void Resize(int newSize, bool forceNewHashCodes)
	{
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	private static bool IsCompatibleKey(object key)
	{
		return false;
	}

	void IDictionary.Add(object key, object value)
	{
	}

	bool IDictionary.Contains(object key)
	{
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return null;
	}

	void IDictionary.Remove(object key)
	{
	}

	public void TrimExcess()
	{
	}
}
