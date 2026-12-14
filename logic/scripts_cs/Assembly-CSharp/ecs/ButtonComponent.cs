using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ButtonComponent : IComponent
{
	[Bytes(2, 4)]
	public int id;

	public int value;

	public bool dynamic;

	public bool autoDestroy;

	[Bytes(2, 4)]
	public int scale;

	public string text;

	[Bytes(2, 4)]
	public int textOffsetX;

	[Bytes(2, 4)]
	public int textOffsetY;

	public Entity parent;

	[Bytes(2, 4)]
	public int offsetX;

	[Bytes(2, 4)]
	public int offsetY;

	public bool isHover;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
