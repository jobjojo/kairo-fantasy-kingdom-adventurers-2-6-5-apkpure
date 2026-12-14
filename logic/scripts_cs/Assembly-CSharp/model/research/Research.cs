using data;
using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.research;

public class Research : ISerializable
{
	public enum State
	{
		None = 0,
		PreparingPoints = 1,
		Startable = 2,
		Running = 3,
		Rebirth = 4
	}

	public const long NON_RESEARCHER_ID = -1L;

	public const int NON_TOWN_ID = -1;

	public State state { get; set; }

	public int dataId { get; set; }

	public int townId { get; set; }

	public long researcherId { get; set; }

	public long finishTimeMs { get; set; }

	public int[] points { get; set; }

	public ResearchData data => null;

	public Entity town => null;

	public Entity researcher => null;

	public long remainingTimeMs => 0L;

	public long remainingTimeSeconds => 0L;

	public long rebirthTimeMs => 0L;

	public long rebirthTimeSeconds => 0L;

	public long rebirthFinishTimeMs { get; set; }

	public int researchCount { get; set; }

	public bool checkResearchCount => false;

	public bool ArePointsFull()
	{
		return false;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
