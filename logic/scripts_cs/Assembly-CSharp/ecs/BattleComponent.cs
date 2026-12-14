using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class BattleComponent : IComponent
{
	public HashSet<Entity> opponents;

	public Queue<Entity> opponentQueue;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
