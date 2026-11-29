using System.Collections.Generic;

public static class DicExtMethod
{
	public static Dictionary<TKey, TValue> TryAdd<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
	{
		// RVA 0xDFF5E0
		if (!dict.ContainsKey(key))
		{
			dict.Add(key, value);
		}
		return dict;
	}

	public static Dictionary<TKey, TValue> AddOrReplace<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
	{
		// RVAs 0xDFF1D4 (int,int), 0xDFF22C (object,object): one generic method
		dict[key] = value;
		return dict;
	}

	public static TValue GetValue<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue defaultValue)
	{
		// RVAs 0xDC56B4 (int,int), 0xDC573C (int,object), 0xDC57C4 (int,float), 0xDC5858 (string,bool), 0xDC58E0 (object,object): one generic method
		if (!dict.ContainsKey(key))
		{
			return defaultValue;
		}
		return dict[key];
	}

	public static Dictionary<TKey, TValue> AddRange<TKey, TValue>(this Dictionary<TKey, TValue> dict, IEnumerable<KeyValuePair<TKey, TValue>> values, bool replaceExisted)
	{
		// RVA 0xDFF284
		foreach (KeyValuePair<TKey, TValue> kv in values)
		{
			if (replaceExisted || !dict.ContainsKey(kv.Key))
			{
				dict[kv.Key] = kv.Value;
			}
		}
		return dict;
	}
}
