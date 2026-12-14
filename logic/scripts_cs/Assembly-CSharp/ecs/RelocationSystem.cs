using System.Collections.Generic;
using System.Collections.ObjectModel;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class RelocationSystem : BaseSystem
{
	[NotSerialized]
	private List<Entity> relocators_;

	public ReadOnlyCollection<Entity> relocators => null;

	public int relocatorsCount => 0;

	public int RelocationShopMaxCapacity => 0;

	public bool CanExpandRelocationShopMaxCapacity => false;

	public RelocationSystem(World world)
		: base(null)
	{
	}

	public void AddRelocator(Entity human)
	{
	}

	public bool RemoveRelocator(Entity human)
	{
		return false;
	}

	public bool ExpandRelocationShopMaxCapacity()
	{
		return false;
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
