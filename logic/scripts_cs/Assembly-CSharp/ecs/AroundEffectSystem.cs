using System.Collections.Generic;
using data;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class AroundEffectSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private class AroundEffectEffect
	{
		public Entity Entity { get; private set; }

		public FacilityData.AroundEffect AroundEffect { get; set; }

		public int Depth { get; private set; }

		public AroundEffectEffect(Entity entity, FacilityData.AroundEffect aroundEffect, int depth)
		{
		}
	}

	[NotSerialized]
	private List<AroundEffectEffect> aroundEffectEffects_;

	public AroundEffectSystem(World world)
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

	private void UpdateAroundEffects(Entity srcFacility)
	{
	}

	private void AddAroundEffectsToAroundFacitilies(Entity srcFacility, bool showsEffect)
	{
	}

	private void AddAroundEffectsToFacility(Entity dstFacility, bool showsEffect)
	{
	}

	private void AddAroundEffects(IEnumerable<FacilityData.AroundEffect> effects, Entity dstFacility, bool showsEffect)
	{
	}

	private void RemoveAroundEffectsFromAroundFacilities(Entity srcFacility)
	{
	}

	private void RemoveAroundEffects(IEnumerable<FacilityData.AroundEffect> effects, Entity dstFacility)
	{
	}

	private IEnumerable<Entity> EnumerateFacilitiesInEffectRange(Entity srcFacility)
	{
		return null;
	}

	private bool CanAffectSurroundingsAroundEffect(Entity srcFacility)
	{
		return false;
	}

	private bool CanBeAffectedBySurroundings(Entity dstFacility, FacilityData.AroundEffect effect)
	{
		return false;
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnLeveledFacilityUp(LeveledFacilityUpEventArgs args)
	{
	}
}
