using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class LandComponent : IComponent
{
	public const int SIZE_S = 0;

	public const int SIZE_M = 1;

	public const int SIZE_L = 2;

	public const int SIZE_XL = 3;

	public static readonly string[] SIZE_NAMES;

	public int id;

	[Bytes(1, 4)]
	public int size;

	[Bytes(2, 4)]
	public int houseId;

	[Bytes(2, 4)]
	public int xi;

	[Bytes(2, 4)]
	public int yi;

	[Bytes(2, 4)]
	public int width;

	[Bytes(2, 4)]
	public int height;

	public int flag;

	public List<Entity> residents;

	[NotSerialized]
	public List<Entity> furnitures;

	public HouseData houseData => null;

	public int capacity => 0;

	public bool isFull => false;

	public bool hasOwner => false;

	public bool isNonOwner => false;

	public bool isHouseSetupFinished => false;

	public Entity owner
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsLiving(Entity resident)
	{
		return false;
	}

	public void FlagOn(int bit)
	{
	}

	public void FlagOff(int bit)
	{
	}

	public bool Check(int bit)
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
