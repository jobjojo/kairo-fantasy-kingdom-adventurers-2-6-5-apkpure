using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class VisitorComponent : IComponent
{
	public const int FLAG_ADVENTURER = 1;

	public static readonly string[] FLAG_NAMES;

	public int id;

	public List<Entity> signboardRoute;

	public int flag;

	public bool isAdventurer => false;

	public bool Check(int bit)
	{
		return false;
	}

	public void On(int bit)
	{
	}

	public void Off(int bit)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
