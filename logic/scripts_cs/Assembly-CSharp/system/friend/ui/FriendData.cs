using java.util;
using kairo.unity.ui;
using kairo.unity.util;
using system.form;

namespace system.friend.ui;

public abstract class FriendData
{
	internal static FriendData instance_;

	public int FRIEND_MAX;

	public string INTRODUCTION_APPLY_SUBJECT;

	public string INTRODUCTION_APPLY_TEXT;

	public string INTRODUCTION_SUBJECT;

	public string INTRODUCTION_TEXT;

	public SecureProperty friSave_;

	public static int FRISAVEP_END;

	public static SecureProperty[] defFriSaveP_;

	public static int FRISAVEI_FLAG;

	public static int FRISAVEI_MINUTE_MY;

	public static int FRISAVEI_MINUTE_PREVIOUS;

	public static int FRISAVEI_MINUTE_DIFF;

	public static int FRISAVEI_MINUTE_TOTAL;

	public static int FRISAVEI_SAVE_VERSION;

	public static int FRISAVEI_END;

	public static int[] defFriSaveI_;

	public static int FRISAVE_FLAG_ABOUT_FRIEND;

	public static int FRISAVEL_END;

	public static long[] defFriSaveL_;

	public static int FRISAVES_FRIEND_NAME;

	public static int FRISAVES_END;

	public static string[] defFriSaveS_;

	public static int FRISAVEB_FRIEND_HISTORY;

	public static int FRISAVEB_NEW_FRIEND;

	public static int FRISAVEB_END;

	public static byte[][] defFriSaveB_;

	public int PLAY_BONUS_INTERVAL_MINUTE;

	public int PLAY_BONUS_MAX;

	public int PLAY_NEW_FRIEND_BONUS;

	public Vector friendList_;

	public Vector applyList_;

	public Vector newFriendList_;

	private Friend randomFriend_;

	private bool friendDataUpdated_;

	public bool alreadyCheckPlayTimeBonus_;

	public bool alreadyCheckNewFriendBonus_;

	public SecureInt previousUpdateMinute_;

	private Vector friendHistory_;

	private long playTimeBegin_;

	private long playTimeSec_;

	internal FriendData()
	{
	}

	public static FriendData GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void Load(byte[] data)
	{
	}

	public byte[] Write()
	{
		return null;
	}

	public void NewGame(bool take)
	{
	}

	public void LoadGame(byte[] data)
	{
	}

	public byte[] WriteGame()
	{
		return null;
	}

	private void PackFriendBinalyData()
	{
	}

	private void UnpackFriendBinalyData()
	{
	}

	public void CgiRegistFriend(string name, long minute)
	{
	}

	public virtual Vector CgiGetFriendList()
	{
		return null;
	}

	public Friend CgiSearchFriend(string friendId)
	{
		return null;
	}

	public void CgiApplyFriend(string friendId)
	{
	}

	public void CgiApproveFriend(string friendId)
	{
	}

	public void CgiRefuseFriend(string friendId)
	{
	}

	public Friend CgiRandomFriend()
	{
		return null;
	}

	public string GetFriendName()
	{
		return null;
	}

	public string GetFriendID()
	{
		return null;
	}

	public void SetFriendName(string name)
	{
	}

	public bool CheckRegistFriend()
	{
		return false;
	}

	public int GetPlayBonus()
	{
		return 0;
	}

	public void RefreshFriendList()
	{
	}

	public bool UpdateRandomFriend()
	{
		return false;
	}

	public bool ExistRandomFriend()
	{
		return false;
	}

	public Friend GetRandomFriend()
	{
		return null;
	}

	private static void DrawGradation(Graphics g, int dx, int dy, int sx, int sy, int w, int h, int sr, int sg, int sb, int dr, int dg, int db)
	{
	}

	public static void ActionSendMail(string subject, string text)
	{
	}

	public bool IsFriendDataUpdated()
	{
		return false;
	}

	public void InitializeData()
	{
	}

	public static bool IsEffectiveRegistName(string name)
	{
		return false;
	}

	public static bool IsEffectiveRegistName(string name, int max)
	{
		return false;
	}

	public FriendForm GetCurrentForm()
	{
		return null;
	}

	public FriendForm GetCurrentForm(Friend friend)
	{
		return null;
	}

	public void UpdatePlayTime()
	{
	}

	public abstract void PlayBonus(int value);
}
