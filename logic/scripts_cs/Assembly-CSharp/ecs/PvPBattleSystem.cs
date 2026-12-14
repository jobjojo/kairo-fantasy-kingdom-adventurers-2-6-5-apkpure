using System.Collections.Generic;
using game.multiplay;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;
using model.battle;

namespace ecs;

public class PvPBattleSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	public struct PvPUserData
	{
		public int friendId;

		public string name;

		public int battleRank;

		public byte[] data;

		public int win;

		public int lose;

		public int rewardId;

		public bool isValidReward;

		public bool isRevengeAtk;

		public long townId;

		public TeamMember dispTeam_;

		public bool IsAlive()
		{
			return false;
		}

		public void Clear()
		{
		}
	}

	public enum MatchLog
	{
		defence = 0,
		offence = 1,
		end = 2
	}

	public enum PvPCache
	{
		Select = 0,
		Random = 1,
		Target = 2,
		Versus = 3,
		NextRand = 4,
		end = 5
	}

	private const int PVP_GENERATION_INTERVAL_FRAME = 12000;

	private static PvPBattleSystem instance_;

	[NotSerialized]
	private int loopCounter_;

	private int frame_;

	[NotSerialized]
	private List<BattleLog>[] matchLog_;

	public const int MATCHLOGLIMITS = 30;

	[NotSerialized]
	private Dictionary<long, List<long>> registerMember_;

	[NotSerialized]
	private PvPUserData[] PvPCacheData_;

	[NotSerialized]
	private Entity randomArenaEntity_;

	[NotSerialized]
	private bool isFirstGeneration_;

	public byte[] usersPvPData { get; private set; }

	public bool isSentUsersPvPData { get; set; }

	public PvPBattleSystem(World world)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public void AddPvPBattlePoint(int point)
	{
	}

	public static void SetPvPCacheData(PvPUserData pvpData, PvPCache type)
	{
	}

	public static PvPUserData GetPvPCacheData(PvPCache type)
	{
		return default;
	}

	public static void ClearPvPCacheData(PvPCache type)
	{
	}

	public static void ClearPvPCacheData(int friendId)
	{
	}

	public static List<BattleLog> GetPvPLogData(MatchLog type)
	{
		return null;
	}

	public static void ClearRandomPvPEntity()
	{
	}

	public List<Entity> GetPvPMember(long townEntityId)
	{
		return null;
	}

	public void SetPvPMember(long townEntityId, List<long> list)
	{
	}

	public void SetNextRandomPvPData()
	{
	}

	public void AddMatchOffenceLog(TeamMember myTeam, PvPUserData targetTeam)
	{
	}

	public void ProcessPvPBattleResult(int state, int changePt)
	{
	}

	public bool IsRevengeTarget(int friendId)
	{
		return false;
	}

	public void ProcessPvPRevenge(int friendId)
	{
	}

	public int UpdateServerMatchLog()
	{
		return 0;
	}

	public void SendMatch()
	{
	}

	public void FetchUsersPvPData()
	{
	}

	public int LotPvPReward(PvPUserData target)
	{
		return 0;
	}

	private void GenerateRandomPvP()
	{
	}

	public static int PvPJoinMax()
	{
		return 0;
	}

	public static int CalcCost(List<Entity> members, bool isRandom)
	{
		return 0;
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public static void DebugClearPvPLog()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
