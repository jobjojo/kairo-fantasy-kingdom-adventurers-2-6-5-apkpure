using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class TriggerSystem : BaseSystem, IInitSystem, ISystem
{
	[NotSerialized]
	private Subset subset_;

	public TriggerSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void OnCellChange(Entity entity, int oldCellKey)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
