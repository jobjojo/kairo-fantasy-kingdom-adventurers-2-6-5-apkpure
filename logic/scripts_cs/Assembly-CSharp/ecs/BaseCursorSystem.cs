using ext.util;
using java.io;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public abstract class BaseCursorSystem : BasePauseSystem, IInitSystem, ISystem
{
	protected Vector2D<int> cursorLocation { get; private set; }

	public BaseCursorSystem(World world)
		: base(null)
	{
	}

	public virtual void Init(World world)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	protected virtual void OnCursorCellChange(Vector2D<int> oldLoc, Vector2D<int> newLoc)
	{
	}

	private void OnCameraTouch(Vector2D<int> pos)
	{
	}

	protected abstract Rect GetDragRect();

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
