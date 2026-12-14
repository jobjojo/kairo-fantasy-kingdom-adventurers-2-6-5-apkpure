using data;
using java.io;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.util;

namespace model.survey;

public class Survey : ISerializable
{
	public int[] DataIds { get; private set; }

	public long SurveyorEntityId { get; private set; }

	public long FinishTimeMillis { get; set; }

	public Location Location { get; private set; }

	public Entity Surveyor => null;

	public long RemainingTimeSeconds => 0L;

	public long RemainingTimeMillis => 0L;

	public Survey()
	{
	}

	public Survey(SurveyData[] datas, Entity surveyor, long finishTimeMillis, Location location)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
