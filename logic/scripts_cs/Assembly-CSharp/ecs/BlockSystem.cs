using System;
using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class BlockSystem : BaseSystem, IInitSystem, ISystem
{
	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> removalBlocks_;

	public BlockSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private Entity SearchSameAreaAdjacentTo(Entity entity)
	{
		return null;
	}

	public Entity SearchBlockContains(Entity entity)
	{
		return null;
	}

	public List<Entity> SearchBlocks(Func<Entity, bool> predicate)
	{
		return null;
	}

	public void FixBlocksTownId(List<(int oldTownId, int newTownId)> fixedTownIds)
	{
	}

	public List<Entity> SearchBlocks(int townId, int mapChipType)
	{
		return null;
	}

	public List<Entity> SearchBlocksByCategory(int townId, int mapChipCategory)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
