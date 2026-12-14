using System.Collections.Generic;

public static class IDictionaryExtension
{
	public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> source, TKey key, TValue defaultValue)
	{
		return default;
	}

	public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> source, TKey key, TValue defaultValue)
	{
		return default;
	}

	public static TValue Pop<TKey, TValue>(this IDictionary<TKey, TValue> source, TKey key, TValue defaultValue)
	{
		return default;
	}

	public static bool IsEmpty<TKey, TValue>(this IDictionary<TKey, TValue> source)
	{
		return false;
	}
}
