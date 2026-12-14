using kairo.unity.surface;
using kairo.unity.ui;

namespace surface;

public class TouchEffect
{
	public SurfaceBase surface_;

	public float x_;

	public float y_;

	public float vx_;

	public float vy_;

	public float ax_;

	public float ay_;

	public long time_;

	public long key_;

	public int id_;

	public object arg_;

	internal long lastFrameTime_;

	public static int ID_BUTTON;

	public static int ID_BUILDTAB;

	public static int ID_HUMAN;

	public static int ID_MAPCHIP;

	public static int ID_TAB;

	public static int ID_TOWN_SHOP_TAB;

	public static int ID_COLLECTION_LIST_TAB;

	public void Init(SurfaceBase surface, int id, float x, float y, TouchComponent component)
	{
	}

	public void Init(SurfaceBase surface, int id, float x, float y, TouchComponent component, object arg)
	{
	}

	public bool Frame()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}
}
