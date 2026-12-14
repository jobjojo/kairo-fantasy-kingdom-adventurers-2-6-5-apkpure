using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;
using kairo.unity.util;
using system.billing.util;

namespace ecs;

[NotSerialized]
public class BanSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable
{
	private struct BanGameBorder(SecureInt id, SecureInt borderGachaTicketsNum)
	{
		public readonly SecureInt Id = null;

		public readonly SecureInt BorderGachaTicketsNum = null;
	}

	private struct BanDiaBorder(SecureInt id, SecureInt bestDiaNum, SecureInt billingCount, SecureInt tapjoyAndKairolandCount, SecureInt diaNumAddedInGameAtOnce)
	{
		public readonly SecureInt Id = null;

		public readonly SecureInt BestDiaNum = null;

		public readonly SecureInt BillingCount = null;

		public readonly SecureInt TapjoyAndKairolandCount = null;

		public readonly SecureInt DiaNumAddedInGameAtOnce = null;
	}

	private struct BanLog(int id, int playTimeMinutes, int bestDiaNum, int billingCount, int tapjoyAndKairolandCount, int bestTownRank, int gachaTicketsNum, int diaNumAddedInGameAtOnce, int reserved3, long timestampMillis, bool giftReceived)
	{
		public readonly int Id = 0;

		public readonly int PlayTimeMinutes = 0;

		public readonly int BestDiaNum = 0;

		public readonly int BillingCount = 0;

		public readonly int TapjoyAndKairolandCount = 0;

		public readonly int BestTownRank = 0;

		public readonly int GachaTicketsNum = 0;

		public readonly int DiaNumAddedInGameAtOnce = 0;

		public readonly int Reserved3 = 0;

		public readonly long TimestampMillis = 0L;

		public readonly bool GiftReceived = false;
	}

	private const int UNCONDITIONAL = -1;

	private static readonly List<BanGameBorder> banGameBorderList;

	private static readonly List<BanDiaBorder> banDiaBorderList;

	private static List<BanLog> banLogs_;

	private static SecureInt ban_;

	private static SecureInt sentBan_;

	private int frame_;

	private static bool inited_;

	public static bool IsBan => false;

	public static bool IsSentBan => false;

	public BanSystem(World world)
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

	private static void VerifyDiaAndBan()
	{
	}

	public static bool CheckAndBanBeforeBattle(IEnumerable<Entity> members)
	{
		return false;
	}

	public static bool CheckAndBanBeforeFirstServerConnect(Entity myHelper)
	{
		return false;
	}

	private static bool CheckAndBanCommon()
	{
		return false;
	}

	public static void EnableSentBanFlag()
	{
	}

	public static void ReleaseBan()
	{
	}

	public static bool CheckBan(string log)
	{
		return false;
	}

	public static void BanDebug()
	{
	}

	public static void ExecuteBan(string reason = "")
	{
	}

	private static void AddBanLog(BanLog log)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public static void OnAddCoinLog()
	{
	}

	public static void OnPurchased(Purchase purchase)
	{
	}

	public static bool OnOpenCoinShop()
	{
		return false;
	}

	public static byte[] SerializeBanLog()
	{
		return null;
	}

	public static void DeserializeBanLog(ByteArrayInputStream stream)
	{
	}
}
