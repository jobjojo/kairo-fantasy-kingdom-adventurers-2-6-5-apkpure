using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class HumanComponent : IComponent
{
	public const int STATE_THINKING = 0;

	public const int STATE_WANDER = 1;

	public const int STATE_GATHER = 2;

	public const int STATE_LIFT = 3;

	public const int STATE_GO_HOME = 4;

	public const int STATE_CRAFTING = 5;

	public const int STATE_SLEEP = 6;

	public const int STATE_EXPLORE = 7;

	public const int STATE_GO_TOWN = 8;

	public const int STATE_BATTLE = 9;

	public const int STATE_DOWN = 10;

	public const int STATE_CONSTRUCT = 11;

	public const int STATE_RESCUE = 12;

	public const int STATE_LOOKOUT = 13;

	public const int STATE_TRANSPORT = 14;

	public const int STATE_GO_GATE = 15;

	public const int STATE_VISIT_TOWN = 16;

	public const int STATE_RETURN_EXIT = 17;

	public const int STATE_SUPPLY_MATERIAL = 18;

	public const int STATE_DESTROYING = 19;

	public const int STATE_CATPTURE_ANIMAL = 20;

	public const int STATE_MINING = 21;

	public const int STATE_USE_FURNITURE = 22;

	public const int STATE_RECOVERY = 23;

	public const int STATE_FARMING = 24;

	public const int STATE_TREASURE_ANALYSING = 25;

	public const int STATE_STAND_BEHIND_REGI = 26;

	public const int STATE_BILLING = 27;

	public const int STATE_BREEDING = 28;

	public const int STATE_RESEARCHING = 29;

	public const int STATE_CONQUERING = 30;

	public const int STATE_WELCOMING = 31;

	public const int STATE_WASTELAND_RESTORING = 32;

	public const int STATE_SCOUTING = 33;

	public const int STATE_REPAIRING = 34;

	public const int STATE_USE_OUTDOOR_FACILITY = 35;

	public const int STATE_DELETE = 36;

	public const int STATE_SHOPPING = 37;

	public const int STATE_SURVEYING = 38;

	public const int STATE_COLLECTING = 39;

	public const int STATE_RAIDING = 40;

	public const int STATE_TALKING = 41;

	public const int STATE_DATING = 42;

	public static readonly string[] STATE_NAMES;

	public const int IMG_SHADOW = 0;

	public const int IMG_BODY = 1;

	public const int IMG_FOOT = 2;

	public const int IMG_SHOES = 3;

	public const int IMG_FACE = 4;

	public const int IMG_MOUTH = 5;

	public const int IMG_EYE = 6;

	public const int IMG_HAIR = 7;

	public const int IMG_HAT = 8;

	public const int IMG_ACCESSARY = 9;

	public const int IMG_HAND = 10;

	public const int IMG_WEAPON = 11;

	public const int IMG_SHIELD = 12;

	public const int IMG_LIFT = 13;

	public const int IMG_FURNITURE = 14;

	public const int IMG_VEHICLE = 15;

	public const int IMG_GADGET = 16;

	public const int IMG_END = 17;

	public const int FLAG_NO_ROUTE = 1;

	public const int FLAG_EXPLORED_ROUND = 2;

	public const int FLAG_HORSE = 4;

	public const int FLAG_SWEAT = 8;

	public const int FLAG_LOOKOUT = 16;

	public const int FLAG_HEIGHT_NO_EFFECT = 32;

	public const int FLAG_CART = 64;

	public const int FLAG_POW = 128;

	public const int FLAG_FARMING = 256;

	public const int FLAG_RECOVERY = 512;

	public const int FLAG_TENT = 1024;

	public const int FLAG_SLEEPY = 2048;

	public const int FLAG_CONQUEST = 4096;

	public const int FLAG_EXPLORE_SUSPENDED = 8192;

	public const int FLAG_DASH = 32768;

	public const int FLAG_DISPATCH = 65536;

	public const int FLAG_RECALL = 131072;

	public const int FLAG_FAVORITE = 262144;

	public const int FLAG_MASTER = 524288;

	public const int FLAG_SURVEY = 1048576;

	public const int FLAG_DASH_ALWAYS = 2097152;

	public const int FLAG_RAID = 4194304;

	public const int FLAG_DATE = 8388608;

	public static readonly string[] FLAG_NAMES;

	public static readonly string[] FLAG_OMMITS;

	public int flag;

	public int targetXi_;

	public int targetYi_;

	[Bytes(2, 1)]
	public int[] imgIds;

	[Bytes(1, 1)]
	public int[] frontResIds;

	[Bytes(2, 1)]
	public int[] frontImgIds;

	[Bytes(1, 1)]
	public int[] backResIds;

	[Bytes(2, 1)]
	public int[] backImgIds;

	[NotSerialized]
	public int animType;

	public string name;

	public int gender;

	public int jobId;

	public int explorerId;

	public int dispatchXi;

	public int dispatchYi;

	public int explorerCount;

	public long staffId;

	public int assignedXi;

	public int assignedYi;

	public int awakeTimer;

	public bool IsDontSleep => false;

	public JobData job => null;

	public JobGroupData jobGroup => null;

	public bool isFavorite => false;

	public bool Check(int bit)
	{
		return false;
	}

	public void FlagOn(int bit)
	{
	}

	public void FlagOff(int bit)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
