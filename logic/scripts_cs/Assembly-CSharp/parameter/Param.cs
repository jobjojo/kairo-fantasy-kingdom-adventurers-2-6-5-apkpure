using data;
using kairo.unity.ecs;

namespace parameter;

public static class Param
{
	public const int Coin = 0;

	public const int Grass = 1;

	public const int Wood = 2;

	public const int Food = 3;

	public const int Iron = 4;

	public const int MagicStone = 5;

	public const int Stamina = 6;

	public const int Treasure = 7;

	public const int Item = 8;

	public const int Egg = 9;

	public const int HP = 10;

	public const int MP = 11;

	public const int Energy = 12;

	public const int Attack = 13;

	public const int Defense = 14;

	public const int Agility = 15;

	public const int Luck = 16;

	public const int PocketMoney = 17;

	public const int Intelligence = 18;

	public const int Dexterity = 19;

	public const int Gathering = 20;

	public const int Movement = 21;

	public const int Love = 22;

	public const int Rank = 23;

	public const int Capacity = 24;

	public const int Life = 25;

	public const int Vitality = 26;

	public const int StaminaStock = 27;

	public const int Animal = 28;

	public const int Deposit = 29;

	public const int UseCount = 30;

	public const int Param3 = 31;

	public const int Param4 = 32;

	public const int Param5 = 33;

	public const int ParamAll = 34;

	public const int Potential = 35;

	public const int GoldCoin = 36;

	public const int SilverCoin = 37;

	public const int CopperCoin = 38;

	public const int InhertNum = 39;

	public const int Offensive = 40;

	public const int Defensive = 41;

	public const int Average = 42;

	public const int Special = 43;

	public const int End = 44;

	private static readonly int[][] ParamTable;

	public static readonly string[] Names;

	public static readonly string[] OmitNames;

	public static readonly string[] PicKeys;

	private static readonly int[] PARAM_IDS_FOR_HUMAN_AVERAGE_LEVEL;

	public static ParamSet CreateTownParamSet()
	{
		return null;
	}

	public static ParamSet Create(MapChipData data, int limitLevel)
	{
		return null;
	}

	public static ParamSet Create(JobData data, int rateBaseLevel, int rateBaseMaxLevel, int initPotentialLevel = 1)
	{
		return null;
	}

	public static ParamSet Create(JobData data, int[][] initParamLevels, int initPotentialLevel = 1)
	{
		return null;
	}

	public static ParamSet CreateAdventurerParamSet(JobData data, int level)
	{
		return null;
	}

	public static ParamSet Create(MonsterData data, int level)
	{
		return null;
	}

	public static ParamSet CreateKingdomParamSet()
	{
		return null;
	}

	public static ParamSet CreateEggParamSet(MonsterData data)
	{
		return null;
	}

	public static int[] GetMatchsParams(int paramId)
	{
		return null;
	}

	public static int GetValue(Entity e, int paramId, int defaultValue = 0)
	{
		return 0;
	}

	public static int GetMaxValue(Entity e, int paramId, int defaultValue = 0)
	{
		return 0;
	}

	public static int GetRate(Entity e, int paramId)
	{
		return 0;
	}

	public static void SetValue(Entity e, int paramId, int value, bool force = false)
	{
	}

	public static int AddValue(Entity e, int paramId, int value)
	{
		return 0;
	}

	public static int SubValue(Entity e, int paramId, int value)
	{
		return 0;
	}

	public static void Full(Entity e, int paramId)
	{
	}

	public static Parameter Get(Entity e, int paramId)
	{
		return null;
	}

	public static int AverageHumanParamLevels(Entity e)
	{
		return 0;
	}

	public static bool IsIllegalParam(Entity e)
	{
		return false;
	}

	public static bool IsIllegalParam(Entity e, bool excludeMonster)
	{
		return false;
	}
}
