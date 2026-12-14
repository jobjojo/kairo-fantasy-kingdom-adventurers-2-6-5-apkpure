using java.io;
using kairo.unity.util;

namespace model.skill;

public struct InvokingSkill(int dataId, int useCount) : ISerializable
{
	public int DataId = 0;

	public int RemainingUseCount = 0;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
