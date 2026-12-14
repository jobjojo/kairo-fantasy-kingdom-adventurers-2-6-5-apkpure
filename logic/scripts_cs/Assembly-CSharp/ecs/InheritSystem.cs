using System.Collections.Generic;
using System.Collections.ObjectModel;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class InheritSystem : BaseSystem
{
	private List<Entity> masterHumans_;

	public ReadOnlyCollection<Entity> masterHumans => null;

	public InheritSystem(World world)
		: base(null)
	{
	}

	public void ExecuteInherit(Entity master, Entity pupil)
	{
	}

	public void CheckAndRemoveMasterList()
	{
	}

	public void AddMasterList(Entity entity)
	{
	}

	public void RemoveMasterList(Entity entity)
	{
	}

	public static int GetMaxMasterHuman()
	{
		return 0;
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
