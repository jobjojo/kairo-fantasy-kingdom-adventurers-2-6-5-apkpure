using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.resident;

public class Parent : ISerializable
{
	public Entity Entity;

	public string Name { get; private set; }

	public int JobId { get; private set; }

	public int SkillSlotNum { get; private set; }

	public Parent()
	{
	}

	public Parent(string name, int jobId, int skillSlotNum, Entity entity)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
