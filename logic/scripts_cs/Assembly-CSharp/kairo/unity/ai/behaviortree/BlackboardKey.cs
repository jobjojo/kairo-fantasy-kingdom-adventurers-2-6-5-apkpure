using System;

namespace kairo.unity.ai.behaviortree;

public class BlackboardKey : IEquatable<BlackboardKey>
{
	public string Key { get; set; }

	public BlackboardKeyType KeyType { get; set; }

	public string Comment { get; set; }

	public BlackboardKey()
	{
	}

	public BlackboardKey(string key, BlackboardKeyType keyType)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(BlackboardKey other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
