using data;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class ExpeditionBattleSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	public class Job
	{
		public readonly JobData Data;

		public int Num;

		public int Gauge;

		public Job(JobData data)
		{
		}
	}

	public const int JOB_LIST_HEIGHT = 49;

	private int loopCounter_;

	private Job[] jobs_;

	private Entity[] bosses_;

	private Subset subset_;

	public Job[] Jobs => null;

	public ExpeditionBattleSystem(World world)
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

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void DrawJobListElement(Graphics g, int index, int x, int y)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public void OnPushJobButton(int index)
	{
	}

	private void OnCollide(CollideEventArgs args)
	{
	}

	private void OnTakeDamage(TakeDamageEventArgs args)
	{
	}

	private void OnProjectileImpact(Entity e)
	{
	}

	private Entity CreateHuman(int row, int jobId, int gender, bool isAlly)
	{
		return null;
	}
}
