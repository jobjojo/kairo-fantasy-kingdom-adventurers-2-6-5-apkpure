using java.io;
using kairo.unity.ecs;

namespace ecs;

public class MapChip : EntityLite
{
	private MapChipComponent mapChip_;

	private PositionComponent position_;

	private CellComponent cell_;

	private DepthComponent depth_;

	private SebComponent seb_;

	private ImageComponent image_;

	private ColorComponent color_;

	private ParameterComponent parameter_;

	private SyncAnimationComponent syncAnimation_;

	private GarbageComponent garbage_;

	private ModifyAnimationComponent modifyAnimation_;

	private GatherableComponent gatherable_;

	private DirectionComponent direction_;

	private ConstructionComponent construction_;

	private MapChipRectComponent mapChipRect_;

	private InvisibleComponent invisible_;

	private MiningComponent mining_;

	private FacilityComponent facility_;

	private TriggerComponent trigger_;

	public override int type => 0;

	public MapChip(long id, World world)
		: base(0L, null)
	{
	}

	public override Entity Add(int componentType, IComponent component)
	{
		return null;
	}

	public override Entity RemoveAll()
	{
		return null;
	}

	public override Entity Remove(int componentType)
	{
		return null;
	}

	public override Entity Change(int componentType, IComponent newComponent)
	{
		return null;
	}

	public override IComponent GetComponent(int componentType)
	{
		return null;
	}

	protected override bool SetComponent(int componentType, IComponent component)
	{
		return false;
	}

	protected override void CopyComponents(Entity clone, Entity entity)
	{
	}

	public override void SerializeComponents(OutputStream stream)
	{
	}

	public override void DeserializeComponents(InputStream stream)
	{
	}

	public override void OnDeserializedComponents()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
