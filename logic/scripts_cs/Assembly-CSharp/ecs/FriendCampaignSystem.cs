using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;
using kairo.unity.util;

namespace ecs;

[NotSerialized]
public class FriendCampaignSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem, ISerializable
{
	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private int eventId_;

	[NotSerialized]
	private int startDay_;

	[NotSerialized]
	private int endDay_;

	[NotSerialized]
	private int addCount_;

	[NotSerialized]
	private static bool clearAnnounce_;

	public static bool clearAnnounce => false;

	public FriendCampaignSystem(World world)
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

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public CampaignData GetCurrentCampaignData()
	{
		return null;
	}

	public int[] GetFriendToatlDefeat(int campaignId)
	{
		return null;
	}

	public int GetRestCampaignTime()
	{
		return 0;
	}

	public void SetEventData()
	{
	}

	public void AddDefeat(int monsterId, int count = 1)
	{
	}

	public bool CheckClear()
	{
		return false;
	}

	public bool IsCampaignTargetMonster(int monsterId)
	{
		return false;
	}

	public int GetDefeatForMonsterId(int monsterId)
	{
		return 0;
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}
}
