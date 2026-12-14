using kairo.unity.ecs;

namespace resource;

public static class AnimationSet
{
	public const int TYPE_NONE = -1;

	public const int TYPE_HUMAN = 0;

	public const int TYPE_MONSTER = 1;

	public const int BEHAVIOR_WAIT = 0;

	public const int BEHAVIOR_WALK = 1;

	public const int BEHAVIOR_EQUIP_WALK = 2;

	public const int BEHAVIOR_EQUIP_WAIT = 3;

	public const int BEHAVIOR_ATTACK = 4;

	public const int BEHAVIOR_LIFT = 5;

	public const int BEHAVIOR_SLEEP = 6;

	public const int BEHAVIOR_DOWN = 7;

	public const int BEHAVIOR_BANZAI = 8;

	public const int BEHAVIOR_ATTACK_SPEAR = 9;

	public const int BEHAVIOR_ATTACK_GUN = 10;

	public const int BEHAVIOR_ATTACK_BOW = 11;

	public const int BEHAVIOR_EQUIP_TORCH = 12;

	public const int BEHAVIOR_HORSE_WALK = 13;

	public const int BEHAVIOR_RESCUE_WALK = 14;

	public const int BEHAVIOR_TIRED_WALK = 15;

	public const int BEHAVIOR_ATTACK_SCOOP = 16;

	public const int BEHAVIOR_EQUIP_CLIMB = 17;

	public const int BEHAVIOR_EQUIP_LOOKOUT = 18;

	public const int BEHAVIOR_EQUIP_LOOKOUT_SLEEP = 19;

	public const int BEHAVIOR_CART = 20;

	public const int BEHAVIOR_CART_LOAD = 21;

	public const int BEHAVIOR_EQUIP_POW = 22;

	public const int BEHAVIOR_HAND = 23;

	public const int BEHAVIOR_LIFT_PRODUCT = 24;

	public const int BEHAVIOR_LIFT_ANIMAL = 25;

	public const int BEHAVIOR_WHEELBARROW = 26;

	public const int BEHAVIOR_WHEELBARROW_LOAD = 27;

	public const int BEHAVIOR_EQUIP_SIT = 28;

	public const int BEHAVIOR_BREEDING = 29;

	public const int BEHAVIOR_DAMAGE = 30;

	public const int BEHAVIOR_ATTACK_MAGIC = 31;

	public const int BEHAVIOR_TIRED_WAIT = 32;

	public const int BEHAVIOR_EQUIP_DASH = 33;

	public const int BEHAVIOR_BATH = 34;

	public const int BEHAVIOR_TALK = 35;

	public const int BEHAVIOR_COOKING = 36;

	public const int BEHAVIOR_EQUIP_LEVELING = 37;

	public const int BEHAVIOR_HORSE_WALK_LOAD = 38;

	public const int BEHAVIOR_FISHING_START = 39;

	public const int BEHAVIOR_FISHING_WAIT = 40;

	public const int BEHAVIOR_FISHING_CAUGHT = 41;

	public const int BEHAVIOR_FISHING_DRAW = 42;

	public static readonly int[][] ANIMATION_SET;

	public static int GetSebId(int type, int behavior, int size = 0)
	{
		return 0;
	}

	public static int GetBehaviorBySebId(int type, int sebId, int size = 0)
	{
		return 0;
	}

	public static void ChangeAnimation(Entity entity, int behavior, bool playsOnce = false)
	{
	}

	public static int GetHumanResourceSetType(int behavior)
	{
		return 0;
	}

	public static void SetHumanImgs(Entity entity)
	{
	}

	public static void SetImgIds(ref int[] imgIds, int set, int[] imgs, int dir)
	{
	}
}
