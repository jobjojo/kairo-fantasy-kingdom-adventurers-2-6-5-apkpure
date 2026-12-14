using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;
using parameter;

namespace ecs;

public class ParameterComponent : IComponent
{
	public ParamSet paramSet;

	public List<Entity> extras;

	public int count => 0;

	public Parameter this[int id] => null;

	public Dictionary<int, Parameter>.KeyCollection keys => null;

	public Dictionary<int, Parameter>.ValueCollection values => null;

	public bool ContainsId(int id)
	{
		return false;
	}

	public Parameter Get(int id)
	{
		return null;
	}

	public int GetValue(int id)
	{
		return 0;
	}

	public int GetValueOrDefault(int id, int defaultValue)
	{
		return 0;
	}

	public int GetMaxValue(int id)
	{
		return 0;
	}

	public int GetMaxValueOrDefault(int id, int defaultValue)
	{
		return 0;
	}

	public int GetRate(int id)
	{
		return 0;
	}

	public int GetRateOrDefault(int id, int defaultValue)
	{
		return 0;
	}

	public int AddIfContainsId(int id, int value)
	{
		return 0;
	}

	public override void OnDeserialized()
	{
	}

	public override string ToString()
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
