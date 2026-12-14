using java.io;

namespace data;

public class MissionData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_MONSTAER_DEFEAT = 0;

	public const int TYPE_FRIEND_CONQUEST = 1;

	public const int TYPE_CONQUEST_DUNGEON = 2;

	public const int TYPE_TOURIST = 3;

	public const int TYPE_MATERIAL_GET = 4;

	public const int TYPE_ITEM_GET = 5;

	private bool complete_;

	private int clearBorder_;

	private int rewardAmount_;

	private int nowValue_;

	private bool open_;

	private int clearCount_;

	public string name { get; private set; }

	public int[][] challengeScr { get; private set; }

	public int condType { get; private set; }

	public int condTarget { get; private set; }

	public int condValueMin { get; private set; }

	public int condValueMax { get; private set; }

	public int rewardId { get; private set; }

	public int rewardValueMin { get; private set; }

	public int rewardValueMax { get; private set; }

	public bool IsComplete => false;

	public int clearBorder => 0;

	public int rewardAmount => 0;

	public int nowValue => 0;

	public bool IsOpen => false;

	public int clearCount => 0;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void StartMission()
	{
	}

	public void CloseMission()
	{
	}

	public string GetMissionTitle()
	{
		return null;
	}

	public void AddNowValue(long add)
	{
	}

	public void SetNowValue(long val)
	{
	}

	public void Complete()
	{
	}

	private int LotClearValue()
	{
		return 0;
	}

	private int LotRewardAmount()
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
