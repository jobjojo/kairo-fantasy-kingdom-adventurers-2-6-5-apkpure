using System;
using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class TownAreaRenderSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	private const int HIDE_AREA_FRAME = 60;

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private Entity focusEntity_;

	[NotSerialized]
	private int frame_;

	public TownAreaRenderSystem(World world)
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

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public void DrawArea(Graphics g, int xi, int yi, int w, int h, int stepX, int stepZ)
	{
	}

	public void DrawInRange(Graphics g, IEnumerable<Vector2D<int>> range, int stepX, int stepZ, Action<int, int> draw)
	{
	}

	private Entity CreateStaffSettingButton(Entity parent)
	{
		return null;
	}

	private void OnCameraTouchClick(Vector2D<int> pos)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
