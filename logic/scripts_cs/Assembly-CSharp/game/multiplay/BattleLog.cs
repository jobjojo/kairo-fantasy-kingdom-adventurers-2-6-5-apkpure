using java.io;
using kairo.unity.util;
using model.battle;

namespace game.multiplay;

public class BattleLog : ISerializable
{
	public enum LogType
	{
		Offence = 0,
		Defence = 1
	}

	public struct BattleLogInfo(string vsInfo)
	{
		public string name_ = null;

		public int rank_ = 0;

		public int owerJobId_ = 0;

		public int gender_ = 0;

		public int weapon_ = 0;

		public int shild_ = 0;

		public int win_ = 0;

		public int lose_ = 0;
	}

	public int vsFriendid_;

	public string vsInfo_;

	public string myInfo_;

	public byte[] data_;

	public int result_;

	public int myScore_;

	public int vsScore_;

	public bool isRevenge_;

	public long timestamp_;

	public bool decision_;

	public bool sendLog_;

	public int key_;

	public LogType type_;

	public bool new_;

	public bool read_;

	public BattleLogInfo vsBattleInfo_;

	public const int REVANGE_HOUR = 24;

	public BattleLog()
	{
	}

	public BattleLog(LogType type)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static string MakeInfo(TeamMember team, string name, int rank, int win, int lose)
	{
		return null;
	}

	private static string Pack(params object[] args)
	{
		return null;
	}

	public void UnpackInfo()
	{
	}

	public void SetBattleInfo(string str)
	{
	}

	public long GetRevangeRemainTime()
	{
		return 0L;
	}
}
