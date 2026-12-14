using data;
using java.io;
using kairo.unity.util;
using main;

namespace game.friend;

public class CampaignFriend : ISerializable
{
	private static AppData apdat_;

	public int dayNum_;

	public int friendId_;

	public int campaignId_;

	public int[] defeatCount_;

	public CampaignFriend()
	{
	}

	public CampaignFriend(int campaignId, int[] defeatCount)
	{
	}

	public bool CheckCampain(CampaignData data)
	{
		return false;
	}

	public void DownloadDeserialize(byte[] datas)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
