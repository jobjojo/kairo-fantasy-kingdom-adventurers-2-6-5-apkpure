using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MapComponent : IComponent
{
	public int width;

	public int height;

	public int sizeW;

	public int sizeH;

	public int stepX;

	public int stepZ;

	public int areaWidth;

	public int areaHeight;

	[NotSerialized]
	public Entity[][] mapChips;

	public Entity[][] areas;

	[NotSerialized]
	public ModifyState[] modifyStates;

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void OnBeforeSerialize()
	{
	}

	public override void OnDeserialized()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
