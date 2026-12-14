using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ModifyAnimatinSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> removeList_;

	public ModifyAnimatinSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
