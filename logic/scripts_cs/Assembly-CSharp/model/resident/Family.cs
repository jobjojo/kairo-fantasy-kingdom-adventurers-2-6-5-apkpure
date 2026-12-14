using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.resident;

public class Family : ISerializable
{
	public FamilyId Id;

	public Couple Couple;

	public Child[] Children;

	public int BirthCount;

	public Entity Father => null;

	public Entity Mother => null;

	public void Serialize(OutputStream stream)
	{
	}

	public void SerializeExtra(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void DeserializeExtra(InputStream stream)
	{
	}
}
