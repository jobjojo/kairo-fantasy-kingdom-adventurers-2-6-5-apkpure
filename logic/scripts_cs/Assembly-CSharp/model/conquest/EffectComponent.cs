using java.io;
using kairo.unity.util;

namespace model.conquest;

public class EffectComponent : IComponent, ISerializable
{
	public enum EffectType
	{
		Normal = 0,
		DamageValue = 1,
		AttackStr = 2
	}

	public EffectType effectType { get; set; }

	public int sebId { get; set; }

	public int imgId { get; set; }

	public int frame { get; set; }

	public int maxFrame { get; set; }

	public int value { get; set; }

	public int layer { get; set; }

	public int scale { get; set; }

	public ComponentType type => ComponentType.Battler;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
