using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.util;

namespace ecs;

public class VehicleRentalSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public class Rental : ISerializable
	{
		public Entity Facility { get; private set; }

		public Entity Tenant { get; private set; }

		public Rental()
		{
		}

		public Rental(Entity facility, Entity tenant)
		{
		}

		public void Serialize(OutputStream stream)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	[NotSerialized]
	private Dictionary<int, List<Entity>> rentalFacilityTable_;

	[NotSerialized]
	private Dictionary<Entity, Rental> rentalTable_;

	[NotSerialized]
	private int loopCounter_;

	public VehicleRentalSystem(World world)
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

	private void AddRentalFacility(Entity facility)
	{
	}

	private void RemoveRentalFacility(Entity facility)
	{
	}

	public bool ReserveToRent(Entity facility, Entity tenant)
	{
		return false;
	}

	public bool Rent(Entity facility, Entity tenant)
	{
		return false;
	}

	public void Return(Entity facility)
	{
	}

	public bool IsRentable(Entity facility)
	{
		return false;
	}

	public List<Entity> SerachRentableFacilities(Entity town)
	{
		return null;
	}

	public Entity SearchRentalFacility(Entity tenant)
	{
		return null;
	}

	public Rental SearchRental(Entity facility)
	{
		return null;
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	public void FixDictionariesTownIdKey(List<(int oldTownId, int newTownId)> fixedTownIds)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
