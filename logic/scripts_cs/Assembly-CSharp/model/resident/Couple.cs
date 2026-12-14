using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.resident;

public class Couple : ISerializable
{
	public const int FRIENDLY_RATE_SCALE = 10;

	public CoupleId Id;

	public Entity Resident1;

	public Entity Resident2;

	public int FriendlyValue;

	public int FriendlyRate => 0;

	public Entity Man => null;

	public Entity Woman => null;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
