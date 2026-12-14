using java.io;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class EnemyComponent : IComponent
{
	public Entity enemyBase;

	public Index areaIndex;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
