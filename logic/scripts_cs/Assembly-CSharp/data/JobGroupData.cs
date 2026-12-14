using java.io;

namespace data;

public class JobGroupData : BaseData
{
	private static int uniqueId_;

	public const int EQUIPMENT_AFFINITY_IMPOSSIBLE = -1;

	public const int EQUIPMENT_AFFINITY_WEAK = 0;

	public const int EQUIPMENT_AFFINITY_NORMAL = 1;

	public const int FLAG_CAN_EQUIP_ATTACK_MAGIC_SKILL = 1;

	public const int FLAG_CAN_EQUIP_RECOVERY_MAGIC_SKILL = 2;

	public const int FLAG_CAN_EQUIP_ATTACK_SKILL = 4;

	public const int FLAG_CAN_SET_LOOKOUT = 8;

	public const int FLAG_CANNOT_SELECT_PARENT_JOB = 16;

	public string name { get; private set; }

	public int[] equipAffinity { get; private set; }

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
