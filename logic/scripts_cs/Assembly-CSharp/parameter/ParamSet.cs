using System.Collections;
using System.Collections.Generic;
using java.io;
using kairo.unity.util;

namespace parameter;

public class ParamSet : IEnumerable<Parameter>, IEnumerable, ISerializable
{
	public class ParamSetBuilder
	{
		public Dictionary<int, Parameter> parameters_;

		public ParamSetBuilder Add(int id, int value, int maxValue = int.MaxValue, int level = 1, int maxLevel = int.MaxValue, int exp = 0, int maxExp = int.MaxValue)
		{
			return null;
		}

		public ParamSet Build()
		{
			return null;
		}
	}

	private Dictionary<int, Parameter> parameters_;

	public int count => 0;

	public Parameter this[int id] => null;

	public Dictionary<int, Parameter>.KeyCollection keys => null;

	public Dictionary<int, Parameter>.ValueCollection values => null;

	public static ParamSetBuilder Builder()
	{
		return null;
	}

	public ParamSet(ParamSetBuilder builder)
	{
	}

	public ParamSet()
	{
	}

	public void AddParameter(int id, int value, int maxValue = int.MaxValue, int level = 1, int maxLevel = int.MaxValue, int exp = 0, int maxExp = int.MaxValue)
	{
	}

	public Parameter Get(int id)
	{
		return null;
	}

	public bool ContainsId(int id)
	{
		return false;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public IEnumerator<Parameter> GetEnumerator()
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
