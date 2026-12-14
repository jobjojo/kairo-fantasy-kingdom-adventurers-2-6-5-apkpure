using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class ResidentComponent : IComponent
{
	public Entity town;

	public Entity land;

	public HashSet<Entity> usedFurnituresOneday;

	public HashSet<Entity> usedOutdoorFacilityOneday;

	public HashSet<Entity> usedShopsOneday;

	public bool isLivingHouse => false;

	public HouseData houseData => null;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
