using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using java.io;
using kairo.unity.attribute;
using kairo.unity.util;

namespace data;

public class FacilityData : BaseData, IPrice, IStock
{
	public struct BonusParam
	{
		public int ParamId;

		public int Value;
	}

	public struct AroundEffect(int category, int type, int value)
	{
		public const int CategoryExp = 0;

		public const int CategoryRecovery = 1;

		public const int CategoryWarehouseCapacity = 2;

		public const int CategoryHpMax = 3;

		public const int CategoryTargetCost = 4;

		public const int CategoriesNum = 5;

		private static readonly string[] CategoryNames;

		private static readonly string[] CategoryValueFormats;

		private static readonly string[] CategoryTextFormats;

		public readonly int Category = 0;

		public readonly int Type = 0;

		public int Value = 0;

		public static string GetCategoryName(int category)
		{
			return null;
		}

		public static string GetCategoryValueFormat(int category)
		{
			return null;
		}

		public static string GetCategoryTextFormat(int category)
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateAroundEffects_003Ed__113 : IEnumerable<AroundEffect>, IEnumerable, IEnumerator<AroundEffect>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private AroundEffect _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FacilityData _003C_003E4__this;

		private int limitLevel;

		public int _003C_003E3__limitLevel;

		private int _003Ci_003E5__2;

		AroundEffect IEnumerator<AroundEffect>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CEnumerateAroundEffects_003Ed__113(int _003C_003E1__state)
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
		IEnumerator<AroundEffect> IEnumerable<AroundEffect>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateLevelupItems_003Ed__87 : IEnumerable<int[]>, IEnumerable, IEnumerator<int[]>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int[] _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int limitLevel;

		public int _003C_003E3__limitLevel;

		public FacilityData _003C_003E4__this;

		private int[][] _003Citems_003E5__2;

		private int _003Ci_003E5__3;

		int[] IEnumerator<int[]>.Current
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
		public _003CEnumerateLevelupItems_003Ed__87(int _003C_003E1__state)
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
		IEnumerator<int[]> IEnumerable<int[]>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateLvupCost_003Ed__90 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FacilityData _003C_003E4__this;

		private int limitLevel;

		public int _003C_003E3__limitLevel;

		private int _003Ci_003E5__2;

		int IEnumerator<int>.Current
		{
			[DebuggerHidden]
			get
			{
				return 0;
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
		public _003CEnumerateLvupCost_003Ed__90(int _003C_003E1__state)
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
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public const int COMBINATION_NONE = 0;

	public const int COMBINATION_STACK = 1;

	public const int COMBINATION_NEIGHBOR = 2;

	private const int COST_TYPE_INDEX = 0;

	private const int MIN_COST_NUM_INDEX = 1;

	private const int MAX_COST_NUM_INDEX = 2;

	public const int QUEUE_INFINITE = -1;

	public const int HP_TYPE_HP = 0;

	public const int HP_TYPE_STOCK = 1;

	public static readonly string[] HP_TYPE_NAMES;

	public const int FLAG_INFINITE_STOCK = 1;

	public const int FLAG_TOWN_AREA_EXPAND = 2;

	public const int FLAG_USE = 4;

	public const int FLAG_CRAFTABLE = 8;

	public const int FLAG_INIT_LOCK = 16;

	public const int FLAG_NO_LVUP = 32;

	public const int FLAG_BELONG = 64;

	public const int FLAG_NO_FACILITY_COMPONENT = 128;

	public const int FLAG_GUEST_USABLE = 256;

	public const int FLAG_LAND_S = 512;

	public const int FLAG_LAND_M = 1024;

	public const int FLAG_LAND_L = 2048;

	public const int FLAG_LAND_XL = 4096;

	public const int FLAG_ASSIGNABLE = 8192;

	public const int FLAG_RESEARCHABLE = 16384;

	public const int FLAG_LODGER_ASSIGNABLE = 32768;

	public const int FLAG_MONSTER_EGG_SETTABLE = 65536;

	public const int FLAG_FOR_MONSTER = 131072;

	public const int FLAG_FOR_ADVENTURER = 262144;

	public const int FLAG_FOR_FRIEND = 524288;

	public const int FLAG_NO_VALUABLE_EFFECT = 1048576;

	public const int FLAG_NO_AROUND_EFFECT = 2097152;

	public const int FLAG_USER_FLIP_HORIZONTAL = 4194304;

	public const int FLAG_USER_FLIP_FRONT_AND_BACK = 8388608;

	public const int FLAG_TREASURE_ANALYZABLE = 16777216;

	public const int FLAG_SPECIAL_FACILITY = 33554432;

	public const int FLAG_FULL_RECOVERY_FACILITY = 67108864;

	public const int FLAG_EXTRA_RECOVERY_FACILITY = 134217728;

	public const int FLAG_SURVEYABLE = 268435456;

	public const int FLAG_AUTO_SERVICE = 536870912;

	public const int FLAG_EVOLUTION_ONLY = 1073741824;

	public const int LEVEL_UP_TYPES_NUM_MAX = 4;

	public const int MAX_LEVEL = 100;

	public static FacilityData nullData;

	private static readonly int[] NoBonusParameters;

	private int level_;

	private int stock_;

	private bool isUpgrading_;

	private long upgradeFinishTimeMillis_;

	[NotSerialized]
	private int[][] costTable_;

	[NotSerialized]
	private SecureInt maxStock_;

	private static int uniqueId_;

	public int maxStock => 0;

	public bool infiniteStock => false;

	public bool hasStock => false;

	public int costTypeNum => 0;

	public int[][] aroundEffects { get; private set; }

	public long remainingUpgradeTimeMillis => 0L;

	public bool forMonster => false;

	public bool forAdventurer => false;

	public bool forFriend => false;

	public int hpType => 0;

	public int level => 0;

	public int stock => 0;

	public bool isUpgrading
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public long upgradeFinishTimeMillis
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public int type { get; private set; }

	public int exp { get; private set; }

	public int[] minCosts { get; private set; }

	public int[] maxCosts { get; private set; }

	public int[] prices { get; private set; }

	public int dataId { get; private set; }

	public int combinatoin { get; private set; }

	public int parentChipId { get; private set; }

	public int[] chips { get; private set; }

	public int wall { get; private set; }

	public int constructionTime { get; private set; }

	public int minHp { get; private set; }

	public int maxHp { get; private set; }

	public int initNum { get; private set; }

	public int validRange { get; private set; }

	public int usePriority { get; private set; }

	public int motion { get; private set; }

	public int offsetX { get; private set; }

	public int offsetY { get; private set; }

	public int offsetZ { get; private set; }

	public int recoveryIntervalFrame { get; private set; }

	public int[] recoveryRates { get; private set; }

	public int[][] bonusParameters { get; private set; }

	public int aroundEffectCategory1 { get; private set; }

	public int aroundEffectType1 { get; private set; }

	public int aroundEffectMinValue1 { get; private set; }

	public int aroundEffectMaxValue1 { get; private set; }

	public int aroundEffectCategory2 { get; private set; }

	public int aroundEffectType2 { get; private set; }

	public int aroundEffectMinValue2 { get; private set; }

	public int aroundEffectMaxValue2 { get; private set; }

	public int aroundEffectCategory3 { get; private set; }

	public int aroundEffectType3 { get; private set; }

	public int aroundEffectMinValue3 { get; private set; }

	public int aroundEffectMaxValue3 { get; private set; }

	public int levelupItemGroupId { get; private set; }

	public int[] minLvupCosts { get; private set; }

	public int[] maxLvupCosts { get; private set; }

	public int minLvupTimeSeconds { get; private set; }

	public int maxLvupTimeSeconds { get; private set; }

	public int minProductCapacity { get; private set; }

	public int maxProductCapacity { get; private set; }

	public int minProductTimeSeconds { get; private set; }

	public int maxProductTimeSeconds { get; private set; }

	public int workCostType { get; private set; }

	public int minWorkCost { get; private set; }

	public int maxWorkCost { get; private set; }

	public int minWorkEffect { get; private set; }

	public int maxWorkEffect { get; private set; }

	public int minWorkTimeSeconds { get; private set; }

	public int maxWorkTimeSeconds { get; private set; }

	public int capacity { get; private set; }

	public int maxQueue { get; private set; }

	public int minUseCountLimit { get; private set; }

	public int maxUseCountLimit { get; private set; }

	public int useCountLimitUnlockItemId { get; private set; }

	public int useCountLimitUnlockItemNum { get; private set; }

	public int craftTermStudioLevel { get; private set; }

	public int craftTermIntelligence { get; private set; }

	public int craftTimeSeconds { get; private set; }

	public int attackPriority { get; private set; }

	public int maxUseCountOneDay { get; private set; }

	public int craftGroup { get; private set; }

	public string explain { get; private set; }

	public int hintEvent { get; private set; }

	public int evolutionChipId { get; private set; }

	public int vehicleId { get; private set; }

	public override void NewGame()
	{
	}

	public bool Levelup()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CEnumerateLevelupItems_003Ed__87))]
	public IEnumerable<int[]> EnumerateLevelupItems(int limitLevel)
	{
		return null;
	}

	public long GetLevelupTimeSeconds(int limitLevel)
	{
		return 0L;
	}

	public long GetLevelupTimeMillis(int limitLevel)
	{
		return 0L;
	}

	[IteratorStateMachine(typeof(_003CEnumerateLvupCost_003Ed__90))]
	public IEnumerable<int> EnumerateLvupCost(int limitLevel)
	{
		return null;
	}

	public bool CheckStock(int num)
	{
		return false;
	}

	public void AddStock(int value)
	{
	}

	public void SubStock(int value)
	{
	}

	public void SetMaxStock(SecureInt max)
	{
	}

	private int ApplyValuableEffect(int cost)
	{
		return 0;
	}

	public int GetFirstCostType()
	{
		return 0;
	}

	public int GetFirstCost()
	{
		return 0;
	}

	public int GetSecondCostType()
	{
		return 0;
	}

	public int GetSecondCost()
	{
		return 0;
	}

	public int GetPrice(SellTarget target)
	{
		return 0;
	}

	public int GetRecoveryRate(int paramId)
	{
		return 0;
	}

	public bool HasAvailableRecoveryRate()
	{
		return false;
	}

	public int GetParamIndex(int paramId)
	{
		return 0;
	}

	private int[] GetBonusParam(int paramId)
	{
		return null;
	}

	private int GetBonusParamExp(int paramId, int level, int limitLevel)
	{
		return 0;
	}

	public int GetBonusParamExp(int paramId, int limitLevel)
	{
		return 0;
	}

	public BonusParam[] GetAvailableBonusParams(int level, int limitLevel)
	{
		return null;
	}

	public int GetAroundEffectCategory(int index)
	{
		return 0;
	}

	public string GetAroundEffectCategoryTextFormat(int index)
	{
		return null;
	}

	public string GetAroundEffectCategoryValueFormat(int index)
	{
		return null;
	}

	public int GetAroundEffectType(int index)
	{
		return 0;
	}

	public int GetAroundEffectValue(int index, int limitLevel)
	{
		return 0;
	}

	[IteratorStateMachine(typeof(_003CEnumerateAroundEffects_003Ed__113))]
	public IEnumerable<AroundEffect> EnumerateAroundEffects(int limitLevel)
	{
		return null;
	}

	public bool HasAroundEffect()
	{
		return false;
	}

	public long GetProductTimeMillis(int limitLevel)
	{
		return 0L;
	}

	public int GetProductCapacity(int limitLevel)
	{
		return 0;
	}

	public int GetWorkCost(int limitLevel)
	{
		return 0;
	}

	public int GetWorkEffect(int limitLevel)
	{
		return 0;
	}

	public int GetWorkTimeSeconds(int limitLevel)
	{
		return 0;
	}

	public int GetWorkTimeFrames(int limitLevel)
	{
		return 0;
	}

	public int GetUseCountLimit(int limitLevel)
	{
		return 0;
	}

	public int GetMaxHp(int level, int limitLevel)
	{
		return 0;
	}

	public int GetMaxHp(int limitLevel)
	{
		return 0;
	}

	private static int EasingByLevel(int min, int max, int level)
	{
		return 0;
	}

	public int GetOffsetX(int dir, int rotation)
	{
		return 0;
	}

	public int GetOffsetY(int dir, int rotation)
	{
		return 0;
	}

	public int GetOffsetZ(int dir, int rotation)
	{
		return 0;
	}

	public void SetOffsetX(int value)
	{
	}

	public void SetOffsetY(int value)
	{
	}

	public void SetOffsetZ(int value)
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
