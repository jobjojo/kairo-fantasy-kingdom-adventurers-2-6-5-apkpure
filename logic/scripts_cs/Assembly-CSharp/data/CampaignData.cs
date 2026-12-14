using java.io;
using kairo.unity.attribute;
using kairo.unity.util;

namespace data;

[NotSerialized]
public class CampaignData : BaseData
{
	private SecureInt[] defeateCount_;

	private SecureByte rewardGet_;

	private int addNum_;

	private static int uniqueId_;

	public int[] defeateCount => null;

	public bool IsRewardGet => false;

	public string name { get; private set; }

	public int sortId { get; private set; }

	public int periodOfTime { get; private set; }

	public int[][] bonusScript { get; private set; }

	public int[][] clearTerm { get; private set; }

	public override void NewGame()
	{
	}

	public void ResetData()
	{
	}

	public void AddDefeatCount(int number, int add = 1)
	{
	}

	public void ReceiveReward()
	{
	}

	public MonsterData GetDefeatTarget(int num)
	{
		return null;
	}

	public byte[] GetSendByteData()
	{
		return null;
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
