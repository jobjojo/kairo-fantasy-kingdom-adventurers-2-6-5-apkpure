using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class ConstructionSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	private const int MAX_WORKERS = 3;

	public const int BUILD_BASE_GROUND_ID = 0;

	private int frame_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> completedEntities_;

	[NotSerialized]
	private List<Entity> priorityResidents_;

	[NotSerialized]
	private Dictionary<int, int> townsBuildersNumTable_;

	public ConstructionSystem(World world)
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

	public void Pause(bool pauseStatus)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	public static void CompleteConstructionImmediately(Entity construction)
	{
	}

	public int GetConstructionCount()
	{
		return 0;
	}

	public Entity SearchConstructionWithoutWorker(Entity worker)
	{
		return null;
	}

	public static void AttachWorker(Entity constructionEntity, Entity workerEntity)
	{
	}

	public static void DetachWorker(Entity constructionEntity, Entity workerEntity)
	{
	}

	private List<Entity> CreatePriorityResidents()
	{
		return null;
	}

	private void SearchAndConstruction()
	{
	}

	public IEnumerable<Entity> EnumerateConstructionsInTown(Entity town)
	{
		return null;
	}

	public static bool ProgressConstruction(Entity constructionEntity, Entity workerEntity)
	{
		return false;
	}

	public static int GetDefualtChipId()
	{
		return 0;
	}

	public static bool IsConstructionParent(Entity e)
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
