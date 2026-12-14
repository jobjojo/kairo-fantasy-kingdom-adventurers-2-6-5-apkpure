using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using java.io;

namespace data;

public class ItemData : BaseData, IName, IStock, IPrice, IGroup, IRank, ICraft, ICopperCoinExchange
{
	public enum CoinType
	{
		Gold = 0,
		Silver = 1,
		Copper = 2
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateCoinItem_003Ed__266 : IEnumerable<ItemData>, IEnumerable, IEnumerator<ItemData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ItemData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		ItemData IEnumerator<ItemData>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateCoinItem_003Ed__266(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<ItemData> IEnumerable<ItemData>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private static int uniqueId_;

	public const int CATEGORY_BONUS = 0;

	public const int CATEGORY_BILLING = 1;

	public const int CATEGORY_DIA = 2;

	public const int CATEGORY_POINT = 3;

	public const int CATEGORY_GLOBAL_ITEM = 4;

	public const int CATEGORY_ITEM = 5;

	public const int CATEGORY_TICKET = 6;

	public const int TYPE_ITEM = 0;

	public const int TYPE_FOOD = 1;

	public const int TYPE_KAIRO_CLUB = 2;

	public const int TYPE_TAPJOY = 3;

	public const int TYPE_SHARE = 4;

	public const int TYPE_REVIEW = 5;

	public const int TYPE_CONSUME = 6;

	public const int TYPE_SUBSCRIPTION = 7;

	public const int TYPE_DIA = 8;

	public const int TYPE_POINT_GRASS = 9;

	public const int TYPE_POINT_WOOD = 10;

	public const int TYPE_POINT_FOOD = 11;

	public const int TYPE_POINT_IRON = 12;

	public const int TYPE_POINT_MAGIC_STONE = 13;

	public const int TYPE_POINT_STAMINA = 14;

	public const int TYPE_COIN_COPPER = 15;

	public const int TYPE_COIN_SILVER = 16;

	public const int TYPE_COIN_GOLD = 17;

	public const int TYPE_FRIEND_TICKET = 18;

	public const int TYPE_JOB_TICKET = 19;

	public const int TYPE_EQUIP_TICKET = 20;

	public const int TYPE_CHIP_TICKET = 21;

	public const int TYPE_ITEM_TICKET = 22;

	public const int BONUS_CATEGORY_NONE = 0;

	public const int BONUS_CATEGORY_GET = 1;

	public const int BONUS_CATEGORY_EXP_GET = 2;

	public const int BONUS_CATEGORY_RECOVERY = 3;

	public const int BONUS_CATEGORY_LIFE_UP = 4;

	public const int BONUS_CATEGORY_COMMAND = 5;

	public const int BONUS_CATEGORY_LEVEL_LIMIT_UP = 6;

	public const int BONUS_CATEGORY_FILL_POINT = 7;

	public const int BONUS_CATEGORY_EXP_PRESENT = 8;

	public const int BONUS_CATEGORY_SKILL = 9;

	public const int BONUS_TYPE_ITEM = 0;

	public const int BONUS_TYPE_COIN = 1;

	public const int BONUS_TYPE_3_PARAMETERS = 31;

	public const int BONUS_TYPE_4_PARAMETERS = 32;

	public const int BONUS_TYPE_5_PARAMETERS = 33;

	public const int BONUS_TYPE_ALL_PARAMETERS = 34;

	public const int EGG_BONUS_TYPE_ATK = 0;

	public const int EGG_BONUS_TYPE_DEF = 1;

	public const int EGG_BONUS_TYPE_AVG = 2;

	public const int EGG_BONUS_TYPE_SP = 3;

	public const int EGG_BONUS_TYPE_ALL = 4;

	public const int BONUS_TYPE_RCV_HP_ALL = 0;

	public const int BONUS_TYPE_RCV_HP = 1;

	public const int BONUS_TYPE_RCV_MP_ALL = 2;

	public const int BONUS_TYPE_RCV_MP = 3;

	public const int BONUS_TYPE_RCV_STAMINA_ALL = 4;

	public const int BONUS_TYPE_RCV_STAMINA = 5;

	public const int BONUS_TYPE_LIFE_UP_ALL = 0;

	public const int BONUS_TYPE_LIFE_UP = 1;

	public const int BONUS_TYPE_LIFE_UNLIMITED = 2;

	public const int BONUS_TYPE_CMD_GO_TOWN_ALL = 0;

	public const int BONUS_TYPE_CMD_GO_TOWN = 1;

	public const int BONUS_TYPE_CMD_WAKE_UP_ALL = 2;

	public const int BONUS_TYPE_CMD_BUILD_SKIP = 3;

	public const int BONUS_TYPE_CMD_RCV_ENERGY = 4;

	public const int BONUS_TYPE_CMD_RESIDENT_SPEED_UP = 5;

	public const int BONUS_TYPE_CMD_AURA = 6;

	public const int BONUS_TYPE_CMD_WASTELAND_RECOVERY = 7;

	public const int BONUS_TYPE_LV_LIMIT_HP = 10;

	public const int BONUS_TYPE_LV_LIMIT_MP = 11;

	public const int BONUS_TYPE_LV_LIMIT_ENERGY = 12;

	public const int BONUS_TYPE_LV_LIMIT_AGL = 13;

	public const int BONUS_TYPE_LV_LIMIT_DEF = 14;

	public const int BONUS_TYPE_LV_LIMIT_SPD = 15;

	public const int BONUS_TYPE_LV_LIMIT_LUCK = 16;

	public const int BONUS_TYPE_LV_LIMIT_INT = 18;

	public const int BONUS_TYPE_LV_LIMIT_DEX = 19;

	public const int BONUS_TYPE_LV_LIMIT_GAT = 20;

	public const int BONUS_TYPE_LV_LIMIT_MOVE = 21;

	public const int BONUS_TYPE_LV_LIMIT_LOVE = 22;

	public const int BONUS_TYPE_LV_LIMIT_ALL = 34;

	public const int BONUS_TYPE_FILL_POINT_ALL = 0;

	public const int BONUS_TYPE_FILL_POINT_GRASS = 1;

	public const int BONUS_TYPE_FILL_POINT_WOOD = 2;

	public const int BONUS_TYPE_FILL_POINT_FOOD = 3;

	public const int BONUS_TYPE_FILL_POINT_IRON = 4;

	public const int BONUS_TYPE_FILL_POINT_MAGIC_STONE = 5;

	public const int BONUS_TYPE_SKILL_SLOT_EXTEND = 0;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_VISITOR_OK = 2;

	public const int FLAG_SELL_ONLY_ONCE = 4;

	public const int FLAG_PRICE_RAISE = 8;

	public const int FLAG_ANY_PLATFORM = 16;

	public const int FLAG_ANDROID = 32;

	public const int FLAG_IOS = 64;

	public const int FLAG_CRAFTABLE = 128;

	public const int FLAG_SHOP_SALE = 256;

	public const int FLAG_SELECT_TOWN_WHEN_GET = 512;

	public const int FLAG_COOKED_GOODS = 1024;

	public const int FLAG_UNUSEABLE = 2048;

	public const int FLAG_BOSS_BATTLE_USEABLE = 4096;

	public const int FLAG_TOOL = 8192;

	public const int FLAG_FOOD = 16384;

	public const int FLAG_MULTIPLE_USABLE = 32768;

	public const int FLAG_HARVEST = 65536;

	public const int FLAG_TRANSPORT_FOOD = 131072;

	public const int FLAG_TRANSPORT_EXCEPT_FOOD = 262144;

	private int stock_;

	private int purchaseCount_;

	private int craftCount_;

	private bool isThrowingLocked_;

	private static readonly int[] COIN_ITEM_TYPES;

	public string name { get; private set; }

	public int category { get; private set; }

	public int type { get; private set; }

	public int sortId { get; private set; }

	public int group { get; private set; }

	public int craftGroup { get; private set; }

	public int rank { get; private set; }

	public int requireLevel { get; private set; }

	public int iconU { get; private set; }

	public int iconV { get; private set; }

	public int currency { get; private set; }

	public int[] prices { get; private set; }

	public int copperCoinExchangeRateNum { get; private set; }

	public string explain { get; private set; }

	public string explain2 { get; private set; }

	public int bonusCategory { get; private set; }

	public int bonusType { get; private set; }

	public int bonusMinValue { get; private set; }

	public int bonusMaxValue { get; private set; }

	public int eggBonusType { get; private set; }

	public int eggBonusValue { get; private set; }

	public int eggBonusExp { get; private set; }

	public int eggBonusTime { get; private set; }

	public int relatedDataId { get; private set; }

	public string billingId { get; private set; }

	public int craftTermStudioLevel { get; private set; }

	public int craftTermIntelligence { get; private set; }

	public int craftTimeSeconds { get; private set; }

	public int initNum { get; private set; }

	public int stock => 0;

	public int maxStock => 0;

	public bool purcahsed => false;

	public int CraftTimeSec => 0;

	public int CraftTermStudioLevel => 0;

	public int CraftTermIntelligence => 0;

	public bool IsCraftable => false;

	public bool IsCrafted => false;

	public bool IsTicket => false;

	public bool IsRequiredSelectTownWhenGet => false;

	public bool IsCoinItem => false;

	public bool IsFood => false;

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

	public bool canExchange => false;

	public static ItemData GoldCoinItem => null;

	public static ItemData SilverCoinItem => null;

	public static ItemData CopperCoinItem => null;

	public bool isCoinShopItem => false;

	public bool isTargetPlatform => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateCoinItem_003Ed__266))]
	public static IEnumerable<ItemData> EnumerateCoinItem()
	{
		return null;
	}

	public static CoinType? ItemDataToCoinType(ItemData item)
	{
		return null;
	}

	public static CoinType? ParamIdToCoinType(int paramId)
	{
		return null;
	}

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

	public void AddCraftCount(int value)
	{
	}

	public void AddPurchaseCount()
	{
	}

	public string GetIconTag()
	{
		return null;
	}

	public int GetRandomBonusValue()
	{
		return 0;
	}

	public bool IsGrobalEffect()
	{
		return false;
	}

	public static int ExchangeGoldCoin(CoinType type, int value, bool roundUp = false)
	{
		return 0;
	}

	public static int ExchangeSilverCoin(CoinType type, int value, bool roundUp = false)
	{
		return 0;
	}

	public static int ExchangeCopperCoin(CoinType type, int value, bool roundUp = false)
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
