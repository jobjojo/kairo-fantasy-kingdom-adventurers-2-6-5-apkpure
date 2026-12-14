using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ModifyAnimationComponent : IComponent
{
	public enum Type
	{
		Pop = 0,
		Swing = 1,
		Fold = 2,
		Blink = 3,
		Shake = 4,
		FadeOut = 5,
		FadeIn = 6,
		Rotate = 7,
		FadeOutAndHide = 8,
		ShowAndFadeIn = 9,
		None = 10,
		Jump = 11
	}

	[Bytes(1, 4)]
	public Type type;

	public float x;

	public float y;

	public float z;

	public float scaleX;

	public float scaleY;

	[Bytes(2, 4)]
	public int angle;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int maxFrame;

	[Bytes(1, 4)]
	public int anchor;

	public bool destroy;

	public bool loop;

	[Bytes(2, 4)]
	public int alpha;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
