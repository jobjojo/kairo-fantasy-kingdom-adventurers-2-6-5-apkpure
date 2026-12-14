using System.Collections.Generic;

namespace kairo.unity.ai.behaviortree;

public class Blackboard
{
	private readonly Dictionary<string, object> dictionary_;

	public object this[string key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	static Blackboard()
	{
	}

	public void Add(string key, object value)
	{
	}

	public bool Remove(string key)
	{
		return false;
	}

	public bool Contains(string key)
	{
		return false;
	}

	public T GetValue<T>(string key)
	{
		return default;
	}

	public object GetValue(string key)
	{
		return null;
	}

	public void SetValue(string key, object value)
	{
	}

	public int GetIntOrDefault(string key, int defaultValue)
	{
		return 0;
	}

	public bool GetBoolOrDefault(string key, bool defaultValue = false)
	{
		return false;
	}
}
