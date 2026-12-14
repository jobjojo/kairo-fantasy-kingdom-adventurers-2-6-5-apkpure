using System.Collections.Generic;

namespace kairo.unity.ai;

public class Blackboard<TKey, TValue>
{
	protected Dictionary<TKey, TValue> data_;

	public int Count => 0;

	public Dictionary<TKey, TValue>.KeyCollection Keys => null;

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

	public Blackboard()
	{
	}

	public Blackboard(Dictionary<TKey, TValue> data)
	{
	}

	public TValue Get(TKey key, TValue defaultValue)
	{
		return default;
	}

	public void Set(TKey key, TValue value)
	{
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public TValue Pop(TKey key, TValue defaultValue)
	{
		return default;
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public void Clear()
	{
	}
}
