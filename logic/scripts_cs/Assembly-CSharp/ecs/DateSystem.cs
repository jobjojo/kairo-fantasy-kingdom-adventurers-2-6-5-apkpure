using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using model.resident;

namespace ecs;

public class DateSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public const int REQUIRED_HOURS = 3;

	private static readonly int[][] ADDITIONAL_FRIENDLY_RATES;

	[NotSerialized]
	private List<Date> dates_;

	public bool IsFull => false;

	public int RemainingCapacity => 0;

	public DateSystem(World world)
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

	public void StartDate(Couple couple)
	{
	}

	public bool CancelDate(Date date)
	{
		return false;
	}

	private void CompleteDate(Date date)
	{
	}

	private static void StartResidentDatingState(Entity resident)
	{
	}

	private static void FinishResidentDatingState(Entity resident)
	{
	}

	public Date SearchDate(Couple couple)
	{
		return null;
	}

	public bool IsDating(Couple couple)
	{
		return false;
	}

	public bool IsDating(Entity resident)
	{
		return false;
	}

	public bool CanDate(Couple couple)
	{
		return false;
	}

	private static bool CanDate(Entity resident)
	{
		return false;
	}

	public static int CalcCostToCompleteDateImmediately(Date date)
	{
		return 0;
	}

	private void OnDecouplingCouple(DecouplingCoupleEventArgs args)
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
