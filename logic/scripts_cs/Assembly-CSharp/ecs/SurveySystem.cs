using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;
using model.survey;

namespace ecs;

public class SurveySystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	[NotSerialized]
	private List<Survey> runningSurveys_;

	[NotSerialized]
	private int loopCounter_;

	public int runningSurveysCount => 0;

	public SurveySystem(World world)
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

	public void StartSurvey(SurveyData[] surveyDatas, Entity surveyor, Location location)
	{
	}

	private void CompleteSurvey(Survey survey)
	{
	}

	public Survey SearchSurvey(int xi, int yi)
	{
		return null;
	}

	public Survey SearchSurvey(Entity surveyor)
	{
		return null;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	public Survey GetRunningSurvey(int index)
	{
		return null;
	}

	public static bool IsLivingInAvailableSurveyRoom(Entity resident)
	{
		return false;
	}

	private static int CalcCostToCompleteImmediately(Survey survey)
	{
		return 0;
	}

	public bool AnySurveyCompleted()
	{
		return false;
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
