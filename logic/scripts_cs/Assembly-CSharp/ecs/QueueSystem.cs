using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class QueueSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public const int QUEUETYPE_VISIT = 0;

	private Subset subset_;

	public QueueSystem(World world)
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

	private bool UpdateQueue(Entity entity)
	{
		return false;
	}

	private bool OnArrivedAtQueue(Entity entity)
	{
		return false;
	}

	public int GetLastQueueIndex(int xi, int yi)
	{
		return 0;
	}

	public Pos GetOrderPosition(Entity entity, int xi, int yi, int dir, int index)
	{
		return default;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
