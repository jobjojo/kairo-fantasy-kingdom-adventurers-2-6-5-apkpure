using System.Collections.Generic;
using kairo.unity.ecs;

namespace ecs;

public class CollectionSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private struct ExhibitReplaceRequest(Entity shelf, Entity land)
	{
		public readonly Entity Shelf = null;

		public readonly Entity Land = null;
	}

	private List<ExhibitReplaceRequest> requests_;

	public CollectionSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void OnAddedExhibitUseCount(AddedExhibitUseCountEventArgs args)
	{
	}

	private void OnChangedExhibitAutoReplaceSetting(ChangedExhibitAutoReplaceSettingEventArgs args)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void AddRequest(Entity shelf, Entity land)
	{
	}

	private void ReplaceExhibit(Entity shelf, Entity land)
	{
	}
}
