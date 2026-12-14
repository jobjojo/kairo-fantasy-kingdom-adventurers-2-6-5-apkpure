using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class TrophySystem : BaseSystem, IDrawSystem, IDrawable
{
	private const int BUF_ID = 0;

	private const int BUF_X = 1;

	private const int BUF_Y = 2;

	private const int BUF_FRAME = 3;

	private const int BUF_STEP = 4;

	private const int TROPHY_GET_STEP_SLIDE_IN = 0;

	private const int TROPHY_GET_STEP_GET = 1;

	private const int TROPHY_GET_STEP_SLIDE_OUT = 2;

	[NotSerialized]
	private List<int[]> completedTrophiesBuffer_;

	[NotSerialized]
	private int ReceivableCount_;

	public int ReceivableCount => 0;

	public TrophySystem(World world)
		: base(null)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Execute()
	{
	}

	public void CheckTrophyState(bool BufferInsert = true)
	{
	}

	public void UpdateTrophyGet()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void DrawTrophyGet(Graphics g)
	{
	}

	public bool ReceiveAllRewards()
	{
		return false;
	}

	public bool ReceiveReward(TrophyData trophy, bool message = true)
	{
		return false;
	}

	public int CountCompletedTrophies()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
