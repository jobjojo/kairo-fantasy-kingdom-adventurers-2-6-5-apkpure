using System.Collections.Generic;
using ecs;
using game.multiplay;
using java.util;
using kairo.unity.ecs;
using main;
using system.friend.ui;

namespace system;

public class GameNetwork
{
	private static AppData apdat_;

	private static GameNetwork selfInstance;

	private static KairoService ks;

	private const string GAME_COL_NAME_FRIEND_ID = "friendid";

	private const string GAME_COL_NAME_FRIEND_NAME = "t_user.name";

	private const string GAME_COL_NAME_APPLI_VERSION_AND_ANDROID_APK_SIZE = "s0";

	private const string GAME_COL_NAME_PVP_INFO = "s1";

	private const string GAME_COL_NAME_TOWN_RANK = "v0";

	private const string GAME_COL_NAME_BEST_DIA_NUM = "v1";

	private const string GAME_COL_NAME_BILLING_COUNT = "v2";

	private const string GAME_COL_NAME_HELPER_COUNT = "v3";

	private const string GAME_COL_NAME_BATTLE_RANK = "v4";

	private const string GAME_COL_NAME_TAPJOY_AND_KAIROLAND_COUNT = "v5";

	private const string GAME_COL_NAME_APPLI_VERSION = "v6";

	private const string GAME_COL_NAME_FRIEND_CHARA = "d0";

	private const string GAME_COL_NAME_CAMPAIGN_DATA = "d1";

	private const string GAME_COL_NAME_PVP_DATA = "d2";

	private const string GAME_COL_NAME_ALIVE = "is_alive";

	private const string GAME_COL_NAME_REG_FRIEND = "reg_friend";

	private const string GAME_COL_NAME_BAN = "ban";

	private const string PVP_STRING_INFO_WIN = "win";

	private const string PVP_STRING_INFO_LOSE = "lose";

	private const string ARENALOG_CGI = "arena_log.php";

	private GameNetwork()
	{
	}

	public static GameNetwork GetInstance()
	{
		return null;
	}

	public bool UpdateUserGameDataOfDia()
	{
		return false;
	}

	public bool UpdateUserGameData(Entity helperChara = null, byte[] campginData = null, byte[] pvpData = null)
	{
		return false;
	}

	public byte[] FetchUsersPvPData()
	{
		return null;
	}

	public bool AddHelperCount(int heplerId)
	{
		return false;
	}

	public int GetHelperCount(int friendid = -1)
	{
		return 0;
	}

	public bool ResetHelperCount(int friendid = -1)
	{
		return false;
	}

	public int SendBattleRanking(long score, int dayNum)
	{
		return 0;
	}

	public int[] RecvBattleScoreRanking(int dayNum)
	{
		return null;
	}

	public bool SendCampaignData(int campaignId)
	{
		return false;
	}

	public bool SendPvPTeamData(byte[] send)
	{
		return false;
	}

	public string PackDataPvPStringInfo()
	{
		return null;
	}

	public string GetPvPStringInfo(string pvpInfo, string searchKey)
	{
		return null;
	}

	public List<PvPBattleSystem.PvPUserData> GetSearchPvPDataList(int count)
	{
		return null;
	}

	public List<PvPBattleSystem.PvPUserData> GetSearchPvPUsers(List<int> friendIds)
	{
		return null;
	}

	protected byte[] ExpandFileData(byte[] value)
	{
		return null;
	}

	public Vector<Friend> TrialFriendList(int max)
	{
		return null;
	}

	public void ConnectArenaLogInsert(BattleLog log)
	{
	}

	public BattleLog[] ConnectArenaLogList(long time)
	{
		return null;
	}

	public void ConnectArenaLogClear()
	{
	}

	public byte[] ConnectArenaLogData(BattleLog log)
	{
		return null;
	}

	private string[][] GetServerData(byte[] recv)
	{
		return null;
	}

	private string[][] GetServerData(string[] datas)
	{
		return null;
	}

	private bool CanConnect()
	{
		return false;
	}

	private bool IsBan()
	{
		return false;
	}

	public bool DebugBecomeFriend(string targetId)
	{
		return false;
	}

	public List<string[]> DebugGetFriendList()
	{
		return null;
	}
}
