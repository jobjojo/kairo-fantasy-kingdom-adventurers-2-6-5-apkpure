using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class ValuableSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private static int[] effectList_;

	private static int[] oldEffects_;

	private int loopCounter_;

	public ValuableSystem(World world)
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

	private static void TotalEffect(int type)
	{
	}

	public static int GetSpEffect(int type)
	{
		return 0;
	}

	public static int GetOldSpEffect(int type)
	{
		return 0;
	}

	public static void ResetEffectList(int type)
	{
	}

	private static IEnumerable<Entity> GetTargetResidents()
	{
		return null;
	}

	private static void ApplyResidentsParamValueUp(int paramId, int diff)
	{
	}

	private static void ApplyResidentsParamMaxValueUp(int paramId, int diff)
	{
	}

	private static void ApplyEffectDifferenceToTargets(int type, int diff)
	{
	}

	public static void OnBeforeChangeValuableStock(int type)
	{
	}

	public static void OnAfterChangedValuableStock(int type)
	{
	}
}
