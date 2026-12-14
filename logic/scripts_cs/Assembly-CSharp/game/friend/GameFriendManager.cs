using System;
using System.Collections.Generic;
using kairo.unity.system;
using kairo.unity.util;
using main;
using system;

namespace game.friend;

public class GameFriendManager
{
	private static AppData apdat_;

	private static KairoService ks;

	private static GameFriendManager instance_;

	private Dictionary<int, GameFriend> gameFriends_;

	private Dictionary<int, CampaignFriend> campaignFriends_;

	private Dictionary<int, SecureLong> friendLastConquestTimes_;

	public static GameFriendManager GetInstance()
	{
		return null;
	}

	public byte[] Write()
	{
		return null;
	}

	public void Read(byte[] data)
	{
	}

	public GameFriend GetGameFriend(int friendId)
	{
		return null;
	}

	public bool ContainsGameFriend(int friendId)
	{
		return false;
	}

	public void CgiRefreshFriend(bool all = false)
	{
	}

	private void RefreshFriends(List<int> friendIds)
	{
	}

	public static void RefreshGameData(List<int> friendIds, string list, Action<GameDataRecord> update, bool refuseWhenFailed)
	{
	}

	public void RemoveNotFriend()
	{
	}

	public List<GameFriend> CgiGeFriendDataList(List<int> friendIds)
	{
		return null;
	}

	public CampaignFriend GetCampaignFriend(int friendId)
	{
		return null;
	}

	public bool ContainsCampaignFriend(int friendId)
	{
		return false;
	}

	public void CgiGetCampaignData(List<int> friendIds)
	{
	}

	public void SetFriendLastConquestTime(int friendId, long timeMillis)
	{
	}

	public bool IsFriendCoolingdownConquest(int friendId)
	{
		return false;
	}

	public long GetRemainingConquestCooldownTimeMillis(int friendId)
	{
		return 0L;
	}

	private long GetEstimatedConquestCooldownFinishTimeMillis(int friendId)
	{
		return 0L;
	}
}
