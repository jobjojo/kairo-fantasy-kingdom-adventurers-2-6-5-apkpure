using System.Collections.Generic;
using ai;
using java.io;
using kairo.unity.util;

namespace kairo.unity.ai;

public class BlackboardLong : Blackboard<BKL, long>, ISerializable
{
	public BlackboardLong()
	{
	}

	public BlackboardLong(Dictionary<BKL, long> data)
	{
	}

	public int GetInt(BKL key, long defaultValue)
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
