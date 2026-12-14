using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;
using parameter;

namespace ecs;

public class StaminaSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	[NotSerialized]
	private int loopCounter_;

	public StaminaSystem(World world)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public void DrawStaminaGauge(Graphics g)
	{
	}

	public void DrawStaminaGauge(Graphics g, int x, int y)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private bool CheckStaminaStock(Entity miningEntity)
	{
		return false;
	}

	public void CollectStaminaFromAllFacilities()
	{
	}

	private void CollectStaminaFrom(Entity facility, bool playsSe, bool showsToast)
	{
	}

	private int CollectStamina(Parameter stock, Parameter stamina)
	{
		return 0;
	}

	private int AddStaminaToTownhall(int value, Entity townhall)
	{
		return 0;
	}

	public int AddStamina(int value, Entity town)
	{
		return 0;
	}

	public int AddStamina(int value)
	{
		return 0;
	}

	public int CalcRecoverCost()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
