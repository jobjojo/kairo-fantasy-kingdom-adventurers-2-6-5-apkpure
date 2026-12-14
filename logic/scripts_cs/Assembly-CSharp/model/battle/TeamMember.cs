using kairo.unity.ecs;

namespace model.battle;

public struct TeamMember
{
	private const int DATA_VERSION = 100;

	private const int MONSTER_DATA_ID_OFFSET = 10000;

	public Entity Leader { get; private set; } = null;

	public Entity[] Entities { get; private set; } = null;

	public TeamMember(Entity leader, Entity[] entities)
	{
	}

	public byte[] UploadSerialize()
	{
		return null;
	}

	public TeamMember(World world, byte[] teamData, bool isDraft = false)
	{
	}
}
