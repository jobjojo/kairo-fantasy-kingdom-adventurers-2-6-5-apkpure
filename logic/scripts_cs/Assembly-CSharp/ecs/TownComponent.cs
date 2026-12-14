using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class TownComponent : IComponent
{
	public int id;

	public int xi;

	public int yi;

	public int width;

	public int height;

	public Entity townhall;

	public List<Entity> territoryChips;

	public string name;

	public int lossCount;

	public int flag;

	public const int FLAG_TODAY_ATTACK_NOTICED = 1;

	public bool Check(int bit)
	{
		return false;
	}

	public void BitOn(int bit)
	{
	}

	public void BitOff(int bit)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
