using data;
using kairo.unity.ecs;
using kairo.unity.math;

namespace model.survey;

public struct SurveyResult
{
	public class Detail
	{
		public readonly int DataId;

		public readonly int SuccessRate;

		public readonly bool Succeeded;

		public bool CanEarnReward { get; set; }

		public bool IsRegrettablyFailure => false;

		public Detail(SurveyData surveyData)
		{
		}
	}

	public readonly Detail[] Details = null;

	public readonly long SurveyorEntityId = 0L;

	public readonly Location Location = default;

	public Entity Surveyor => null;

	public SurveyResult(SurveyData[] surveyDatas, Entity surveyor, Location location)
	{
	}
}
