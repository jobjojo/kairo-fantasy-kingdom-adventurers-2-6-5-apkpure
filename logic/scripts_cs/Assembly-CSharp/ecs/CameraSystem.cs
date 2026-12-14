using java.io;
using java.util;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;

namespace ecs;

[NotSerialized]
public class CameraSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public const int PINCH_SACLE_PADDING = 40;

	private Entity camera_;

	private bool dirty_;

	private Vector<int[]> touchCameraPoint_;

	private bool touchDragCamera_;

	private bool touchCursorRevision_;

	private int pinchScaleValue_;

	private int[] getScaleRange_tmp;

	public CameraSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void OnTouchCamera(TouchEvent e)
	{
	}

	public void SetCameraPosition(float x, float y)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
