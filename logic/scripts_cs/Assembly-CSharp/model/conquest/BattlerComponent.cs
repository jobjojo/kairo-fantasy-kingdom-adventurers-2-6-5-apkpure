using data;
using java.io;
using kairo.unity.util;

namespace model.conquest;

public class BattlerComponent : IComponent, ISerializable
{
	public int maxHp { get; set; }

	public int hp { get; set; }

	public int maxMp { get; set; }

	public int mp { get; set; }

	public int attack { get; set; }

	public int defense { get; set; }

	public int agility { get; set; }

	public int dexterity { get; set; }

	public int luck { get; set; }

	public int attackGauge { get; set; }

	public int frame { get; set; }

	public int state { get; set; }

	public int teamId { get; set; }

	public int grid { get; set; }

	public int dir { get; set; }

	public int weaponId { get; set; }

	public int shieldId { get; set; }

	public bool isLeader { get; set; }

	public ComponentType type => ComponentType.Battler;

	public EquipData weapon => null;

	public EquipData shield => null;

	public int hpRate => 0;

	public int mpRate => 0;

	public bool isAlive => false;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
