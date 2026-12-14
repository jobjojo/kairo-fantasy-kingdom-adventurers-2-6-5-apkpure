using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class BonusButtonSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	public const int EX_BONUS_KAIRO = 0;

	public const int EX_BONUS_TAPJOY = 1;

	public const int EX_BONUS_CAPTURE = 2;

	public const int EX_BONUS_NEW_WORK = 3;

	public const int EX_BONUS_BEGNNER = 4;

	public const int EX_BONUS_FIRST_OF_MONTH = 5;

	public const int EX_BONUS_TRIAL = 6;

	public const int EX_BONUS_CHAT = 7;

	public const int EX_BONUS_LOGIN_EVERY_5_DAYS = 8;

	public const int EX_BONUS_END = 9;

	private long[] lastClickDate_;

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private int[] exContentsList_;

	private static bool purchasedBeginnerSale_;

	private static bool purchasedFirstOfMonthSale_;

	private static bool purchasedLoginEvery5DaysSale_;

	public BonusButtonSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void InitArray()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public void LotExContents()
	{
	}

	public static long GetRestBeginnerSaleTimeMillis()
	{
		return 0L;
	}

	public static bool PurchasedBeginnerSale()
	{
		return false;
	}

	public static long GetRestFirstOfMonthSaleTimeMillis()
	{
		return 0L;
	}

	public static bool PurchasedFirstOfMonthSale()
	{
		return false;
	}

	public static long GetRestLoginEvery5DaysSaleTimeMillis()
	{
		return 0L;
	}

	public static bool PurchasedLoginEvery5DaysSale()
	{
		return false;
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public void SetLastClickDate(int value, long time = -1L)
	{
	}

	private int GetDefineNum(int value)
	{
		return 0;
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private static ItemData SearchAvailableShareBonusItem()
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
