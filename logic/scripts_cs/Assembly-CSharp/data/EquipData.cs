using java.io;
using kairo.unity.ecs;

namespace data;

public class EquipData : BaseData, IName, IStock, IPrice, IGroup, IRank, ICraft, ICopperCoinExchange
{
	public const int MAX_LEVEL = 99;

	public const int CATEGORY_WEAPON = 0;

	public const int CATEGORY_ARMOR = 1;

	public const int CATEGORY_ACCESSORY = 2;

	public const int TYPE_HAND = 0;

	public const int TYPE_SWORD = 1;

	public const int TYPE_WAND = 2;

	public const int TYPE_AX = 3;

	public const int TYPE_SPEAR = 4;

	public const int TYPE_HAMMER = 5;

	public const int TYPE_STICK = 6;

	public const int TYPE_GUN = 7;

	public const int TYPE_BOW = 8;

	public const int TYPE_BOOK = 9;

	public const int TYPE_TOOL = 10;

	public const int TYPE_SHIELD = 11;

	public const int TYPE_BODY = 12;

	public const int TYPE_HEAD = 13;

	public const int TYPE_ACCESSORY = 14;

	public const int FLAG_EMPTY = 1;

	public const int FLAG_BUILD = 2;

	public const int FLAG_LEVELING = 4;

	public const int FLAG_TORCH = 8;

	public const int FLAG_CRAFTABLE = 16;

	public const int FLAG_INIT_EQUIP = 32;

	public const int FLAG_FISHING_ROD = 64;

	public const int FLAG_FISHING_NET = 128;

	public const int FLAG_INIT_FIND = 256;

	public const int FLAG_PROJECTILE = 512;

	public const int FLAG_FOR_WOMEN = 1024;

	public const int FLAG_WASTELAND_RESTORING = 2048;

	public const int FLAG_BUTTERFLY_NET = 4096;

	public static readonly int[][] CATEGORY_PARAM_IDS;

	private int level_;

	private int maxLevel_;

	private int stock_;

	private int craftCount_;

	private bool isThrowingLocked_;

	private int exp_;

	private static int uniqueId_;

	public int level => 0;

	public int maxLevel => 0;

	public int stock => 0;

	public int maxStock => 0;

	public int CraftTimeSec => 0;

	public int CraftTermStudioLevel => 0;

	public int CraftTermIntelligence => 0;

	public bool IsCraftable => false;

	public bool IsCrafted => false;

	public int exp => 0;

	public int maxExp => 0;

	public string partName => null;

	public bool isThrowingLocked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int pvpOpponentEquipLevel { get; set; }

	public EquipData equipDataForUnlock => null;

	private int[] lockLevels => null;

	private int[] lockCondValues => null;

	private int[] lockCoinOpens => null;

	public bool canExchange => false;

	public string name { get; private set; }

	public int category { get; private set; }

	public int type { get; private set; }

	public int sortId { get; private set; }

	public int group { get; private set; }

	public int rank { get; private set; }

	public int res { get; private set; }

	public int img { get; private set; }

	public int motion { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int unlockEquip { get; private set; }

	public int expRate { get; private set; }

	public int attribute { get; private set; }

	public int[][] parameters { get; private set; }

	public int shootingRange { get; private set; }

	public int currency { get; private set; }

	public int mixBonusExp { get; private set; }

	public int[] prices { get; private set; }

	public int copperCoinExchangeRateNum { get; private set; }

	public int productCost { get; private set; }

	public int craftTermStudioLevel { get; private set; }

	public int craftTermIntelligence { get; private set; }

	public int craftTimeSeconds { get; private set; }

	public override void NewGame()
	{
	}

	public void AddStock(int num)
	{
	}

	public void SubStock(int num)
	{
	}

	public int GetPrice(SellTarget target)
	{
		return 0;
	}

	private int GetParamValue(int paramId, int level = 0)
	{
		return 0;
	}

	private int[] GetParam(int paramId)
	{
		return null;
	}

	private int GetParamIndex(int paramId)
	{
		return 0;
	}

	public bool AddExpAndLevelup(int add)
	{
		return false;
	}

	private int GetMaxExp(int level)
	{
		return 0;
	}

	public int GetNextLockRestExp()
	{
		return 0;
	}

	public int GetTotalParamValue(Entity e)
	{
		return 0;
	}

	public int GetEvaluation(Entity e)
	{
		return 0;
	}

	public static int GetParamValue(Entity e, EquipData equip, int paramId, int level = 0)
	{
		return 0;
	}

	public bool IsGrowLock()
	{
		return false;
	}

	public bool IsMaxLevel()
	{
		return false;
	}

	public void OpenLock()
	{
	}

	public int GetOpenEquipCost()
	{
		return 0;
	}

	public int GetOpenCoinCost()
	{
		return 0;
	}

	public static int Diff(EquipData src, EquipData dst, int paramId, Entity e)
	{
		return 0;
	}

	public void AddCraftCount(int value)
	{
	}

	public static bool CanEquip(Entity e, EquipData equip)
	{
		return false;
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
