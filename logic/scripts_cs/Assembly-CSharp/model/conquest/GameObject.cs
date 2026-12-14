using java.io;
using kairo.unity.ecs;
using kairo.unity.type;
using kairo.unity.util;

namespace model.conquest;

public class GameObject : ISerializable
{
	private Point point_;

	public int x
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int y
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int h
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public IComponent[] components { get; set; }

	public BattlerComponent battler => null;

	public HumanComponent human => null;

	public MonsterComponent monster => null;

	public TreasureComponent treasure => null;

	public EffectComponent effect => null;

	public AnimationComponent animation => null;

	public ProjectileComponent projectile => null;

	public ItemComponent item => null;

	public AttackComponent attack => null;

	public bool hasBattler => false;

	public bool hasHuman => false;

	public bool hasMonster => false;

	public bool hasTreasure => false;

	public bool hasEffect => false;

	public bool hasAnimation => false;

	public bool hasProjectile => false;

	public bool hasItem => false;

	public bool hasAttack => false;

	public GameObject AddComponent<T>(T component) where T : IComponent
	{
		return null;
	}

	public GameObject RemoveComponent(ComponentType type)
	{
		return null;
	}

	public bool HasComponent(ComponentType type)
	{
		return false;
	}

	public IComponent GetComponent(ComponentType type)
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public GameObject AddProjectile(Point start, Point end, int speed, int maxHeight, int maxFrame, GameObject parent = null)
	{
		return null;
	}

	public static GameObject CreateHuman(Entity e, int x = 0, int y = 0)
	{
		return null;
	}

	public static GameObject CreateMonster(Entity e, int dataId, int level, int distanceRate, int x = 0, int y = 0, int flag = 0)
	{
		return null;
	}

	public static GameObject CreateTreasure(int treasrueDataId, int distanceRate, int x, int y)
	{
		return null;
	}

	public static GameObject CreateEffect(EffectComponent.EffectType effectType, int effectId, int x, int y, int scale = 100)
	{
		return null;
	}

	public static GameObject CreateEffect(EffectComponent.EffectType effectType, int sebId, int x, int y, int maxFrame, int value = 0, int imgId = -1, int layer = -1, int scale = 100)
	{
		return null;
	}

	public static GameObject CreateItem(Point point)
	{
		return null;
	}
}
