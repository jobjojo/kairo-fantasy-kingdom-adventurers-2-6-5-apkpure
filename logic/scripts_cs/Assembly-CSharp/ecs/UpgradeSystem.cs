using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class UpgradeSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	[NotSerialized]
	private List<Entity> upgradingFacilities_;

	public UpgradeSystem(World world)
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

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	public void StartUpgrade(Entity facilityEntity)
	{
	}

	public void FinishUpgrade(Entity facilityEntity)
	{
	}

	private int CalcSpeedUpCost(long remainingTimeSeconds)
	{
		return 0;
	}

	public bool IsThereUpgradingFacilityInTown(Entity town)
	{
		return false;
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
