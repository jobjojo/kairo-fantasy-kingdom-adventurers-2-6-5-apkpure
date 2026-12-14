using System.Collections.Generic;
using data;
using game.gacha;
using java.io;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class GachaSystem : BaseSystem, IInitSystem, ISystem, IDrawSystem, IDrawable, IPausable
{
	public enum LotCount
	{
		One = 1,
		Ten = 10
	}

	public static readonly Dictionary<GachaType, int[]> GachaTypePrizeTable;

	public GachaSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public List<GachaPrize> Lot(GachaType gachaType, LotCount count)
	{
		return null;
	}

	public List<GachaPrize> Lot(GachaType gachaType, int count, bool isFriendGacha = false)
	{
		return null;
	}

	private int GetNoPrizeRank(GachaType type)
	{
		return 0;
	}

	public List<GachaPrize> GetPossiblePrizeList(GachaType gachaType, bool isFriendGacha = false)
	{
		return null;
	}

	public BaseGacha GetDuringGachaData(GachaType gachaType)
	{
		return null;
	}

	private int GetBaseCoinCost(GachaType gachaType, LotCount count)
	{
		return 0;
	}

	public int GetCoinCost(GachaType gachaType, LotCount count)
	{
		return 0;
	}

	public static BaseGacha[] GetGachaDataArray(GachaType gachaType)
	{
		return null;
	}

	private int DecidePrizeType(GachaType gachaType)
	{
		return 0;
	}

	private BaseData GetPrizeData(int prizeType, int group, int rank)
	{
		return null;
	}

	private GachaPrize CreateGachaPrize(int dataType, int dataId, int rank)
	{
		return default;
	}

	private int LotGroup(int[][] groupRateTable)
	{
		return 0;
	}

	public static int DataTypeToGachaType(GachaType dataType)
	{
		return 0;
	}

	public static int DataTypeToGachaCurrency(GachaType dataType)
	{
		return 0;
	}

	public static LotCount[] DataTypeToGachaLotCount(GachaType dataType)
	{
		return null;
	}

	public string GetGachaExplainText(GachaType gachaType)
	{
		return null;
	}

	public static int GetPrizeEarnNum(int prizeType, int prizeDataId)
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
