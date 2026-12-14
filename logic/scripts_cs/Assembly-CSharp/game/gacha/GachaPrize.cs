using data;

namespace game.gacha;

public struct GachaPrize(int dataType, int dataId, int rank)
{
	public const int RANK_F = 0;

	public const int RANK_E = 1;

	public const int RANK_D = 2;

	public const int RANK_C = 3;

	public const int RANK_B = 4;

	public const int RANK_A = 5;

	public const int RANK_S = 6;

	public const int RANK_END = 7;

	public static readonly string[] RANK_ALPHABETS;

	public int DataType = 0;

	public int DataId = 0;

	public int Rank = 0;

	public T GetData<T>() where T : BaseData
	{
		return null;
	}

	public string GetName()
	{
		return null;
	}

	public static string GetTypeName(GachaType gachaType)
	{
		return null;
	}
}
