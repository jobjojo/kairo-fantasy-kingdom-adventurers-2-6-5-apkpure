using System.Collections.Generic;
using ai;
using java.io;
using kairo.unity.util;

namespace kairo.unity.ai;

public class BlackboardInt : Blackboard<BKI, int>, ISerializable
{
	public BlackboardInt()
	{
	}

	public BlackboardInt(Dictionary<BKI, int> data)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
