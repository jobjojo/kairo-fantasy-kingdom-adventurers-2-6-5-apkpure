using java.io;
using kairo.unity.ecs;

namespace ecs;

public class QueueComponent : IComponent
{
	public int targetType_;

	public int targetXi_;

	public int targetYi_;

	public int targetModelId_;

	public int queueModelId_;

	public int queueType_;

	public int queueXi_;

	public int queueYi_;

	public int queueDirection_;

	public int queueIndex_;

	public bool queueing_;

	public int queueWiatFrame_;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
