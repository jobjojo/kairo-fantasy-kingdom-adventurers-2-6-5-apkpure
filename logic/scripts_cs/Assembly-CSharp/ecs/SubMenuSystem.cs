using java.io;
using kairo.unity.ecs;
using kairo.unity.surface;

namespace ecs;

public class SubMenuSystem : BasePauseSystem, IInitSystem, ISystem
{
	public SubMenuSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public static void ShowSubMenu(World world, int x, int y, int[] subMenuIds, Entity parent = null)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	public void DestroyAllSubMenus()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
