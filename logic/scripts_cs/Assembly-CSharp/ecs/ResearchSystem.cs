using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using model.research;

namespace ecs;

[NotSerialized]
public class ResearchSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private Dictionary<int, Research> researchTable_;

	private List<Research> runningResearches_;

	private List<Research> unfoundResearches_;

	private List<Research> rebirthResearches_;

	public ICollection<Research> researches => null;

	public ResearchSystem(World world)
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

	public void CheckAndFindResearches()
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	public void FindResearch(Research research)
	{
	}

	public void AttachResearcher(Research research, Entity researcher)
	{
	}

	public bool StartResearch(Research research)
	{
		return false;
	}

	public void CompleteResearch(Research research)
	{
	}

	public void CancelResearch(Research research)
	{
	}

	public void RebirthComplate(Research research)
	{
	}

	public void ApplyResearchResult(Research research)
	{
	}

	public bool IsRunningResearch(Entity facilityEntity)
	{
		return false;
	}

	public Research SearchFacilityResearch(Entity facilityEntity)
	{
		return null;
	}

	public Research SearchHumanResearch(Entity humanEntity)
	{
		return null;
	}

	public Research SearchResearch(ResearchData data)
	{
		return null;
	}

	public static Entity SearchAvailableLabAtHomeOf(Entity researcher)
	{
		return null;
	}

	public int GetRunningResearchCount()
	{
		return 0;
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnChangeHour(int oldHour, int newHour)
	{
	}

	public bool IsAttached(Entity researcher)
	{
		return false;
	}

	public int GetResearchCount(ResearchData data)
	{
		return 0;
	}

	public int TotalResearchCount()
	{
		return 0;
	}

	public bool IsResearched(ResearchData data)
	{
		return false;
	}

	public bool IsFindTermTextReleased(Research research)
	{
		return false;
	}

	public static int CalcCostToCompleteImmediately(Research research)
	{
		return 0;
	}

	public static int CalcCostToRebirthImmediately(Research research)
	{
		return 0;
	}

	public void FixResearchesTownId(List<(int oldTownId, int newTownId)> fixedTownIds)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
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
