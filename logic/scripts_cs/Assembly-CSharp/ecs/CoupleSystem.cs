using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using model.resident;

namespace ecs;

public class CoupleSystem : BaseSystem, IInitSystem, ISystem
{
	[NotSerialized]
	private int createdCouplesNum_;

	[NotSerialized]
	private Dictionary<Entity, List<Couple>> coupleTable_;

	[NotSerialized]
	private Dictionary<CoupleId, Couple> coupleTableById_;

	public CoupleSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public Couple CreateCouple(Entity resident1, Entity resident2)
	{
		return null;
	}

	private void AddCouple(Couple couple)
	{
	}

	private void RemoveCouple(Couple couple)
	{
	}

	private void RemoveAllCouples(Entity resident)
	{
	}

	public static void IncreaseFriendlyValue(Couple couple, int value)
	{
	}

	public static void DecreaseFriendlyValue(Couple couple, int value)
	{
	}

	public static void SetFriendlyValueToMax(Couple couple)
	{
	}

	private static void ChangeFriendlyValue(Couple couple, int change)
	{
	}

	public static int GetMaxFriendlyValue(Couple couple)
	{
		return 0;
	}

	public bool AnyMarriageableCouple(Entity town)
	{
		return false;
	}

	public IEnumerable<Couple> EnumerateMarriageableCouples(Entity town)
	{
		return null;
	}

	public IEnumerable<Couple> EnumerateCouplesOfResident(Entity resident)
	{
		return null;
	}

	public IEnumerable<Couple> EnumerateCouplesThatCanIncreaseFriendly()
	{
		return null;
	}

	public Couple SearchCoupleById(CoupleId id)
	{
		return null;
	}

	private static bool CanCouple(Entity resident)
	{
		return false;
	}

	private void OnAddedLodger(AddedLodgerEventArgs args)
	{
	}

	private void OnRemovedLodger(RemovedLodgerEventArgs args)
	{
	}

	private void OnMarried(MarriedEventArgs args)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}
}
