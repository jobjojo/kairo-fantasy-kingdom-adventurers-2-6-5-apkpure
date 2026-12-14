using data;
using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class MissionSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	private const int PRODCTION_TIME = 100;

	public const int MISSION_BAR_WIDTH = 240;

	public const int MISSION_BAR_HEIGHT = 26;

	private static MissionSystem missionSys_;

	private int loopCounter_;

	private SubForm dialog_;

	private int challengingMissionDataId => 0;

	private MissionData challengingMissionData => null;

	private bool isChallenging => false;

	public MissionSystem(World world)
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

	private void DropPopupBar()
	{
	}

	public void ResultAndStart()
	{
	}

	public static void CheckAndAddPoint(int type, long add, int target = -1)
	{
	}

	private void _CheckAndAddPoint(int type, long add, int target = -1)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	public void MissionClearCheck()
	{
	}

	public int[] ToDayMissionCount()
	{
		return null;
	}

	public bool IsChallengingMission(int dataId)
	{
		return false;
	}

	public void Pause(bool pauseStatus)
	{
	}
}
