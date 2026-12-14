using System.Collections.Generic;
using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace ecs;

public class DispatchSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	public class Dispatch : ISerializable
	{
		[NotSerialized]
		public int xi;

		[NotSerialized]
		public int yi;

		[NotSerialized]
		public List<Entity> explorers;

		public Dispatch(int xi, int yi)
		{
		}

		public Dispatch()
		{
		}

		public void Serialize(OutputStream stream)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	private List<Dispatch> dispatchs_;

	[NotSerialized]
	private SubForm dialog_;

	[NotSerialized]
	private int loopCounter_;

	public int dispatchsCount => 0;

	public DispatchSystem(World world)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private Dispatch SearchDispatch(int xi, int yi)
	{
		return null;
	}

	public Dispatch SearchDispatch(Entity explorer)
	{
		return null;
	}

	private Entity SearchExplorer(int explorerId)
	{
		return null;
	}

	private Dispatch AddDispatch(int xi, int yi)
	{
		return null;
	}

	private int NextExplorerId()
	{
		return 0;
	}

	public void AddExplorer(int xi, int yi, Entity explorer)
	{
	}

	public void RemoveExplorer(Entity explorer)
	{
	}

	public void CancelExplore(Entity explorer)
	{
	}

	private void FinishDispatch(Dispatch dispatch)
	{
	}

	public static bool CanDispatch(Entity e)
	{
		return false;
	}

	public int CountSuspendedExplorer()
	{
		return 0;
	}

	public IEnumerable<Entity> SearchSuspendedExplorers(Entity town)
	{
		return null;
	}

	public static void RecallExplorer(Entity explorer, bool immediately)
	{
	}

	public void ResumeExplore(Entity explorer)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	private void OnAddTownArea(TownArea area)
	{
	}

	public Dispatch GetDispatch(int index)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
