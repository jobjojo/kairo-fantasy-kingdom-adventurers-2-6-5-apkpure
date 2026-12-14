using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class CameraScrollSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable
{
	public delegate void CameraScrollCallBack();

	private Vector2D<int> olsCameraPos_;

	private Vector2D<int> targetPos_;

	private int scrollLength_;

	private int scrollFrame_;

	private static bool duringCamera_;

	private const int BASE_CAMERA_SCROLL_FRAME = 10;

	private CameraScrollCallBack OnArrived_;

	private int cameraFlag_;

	public const int FLAG_BOSS = 2;

	public CameraScrollSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public static bool IsScrollingCamera()
	{
		return false;
	}

	public void StartScrollCamera(int targetXi, int targetYi, CameraScrollCallBack arrivedMethod = null, int cameraFlag = 0, int scrLen = -1)
	{
	}

	public void ResetScrollCamera()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool ScrollCameraEasing(int xi, int yi, int frame, int length = 10)
	{
		return false;
	}

	public bool ScrollCamera(int xi, int yi, float speed = 25f)
	{
		return false;
	}
}
