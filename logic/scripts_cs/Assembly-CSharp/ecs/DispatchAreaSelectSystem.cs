using ext.util;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class DispatchAreaSelectSystem : BaseCursorSystem, IUpdateSystem, ISystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private int frame_;

	private Entity explorer_;

	private bool skipDraw_;

	private bool canSurvey_;

	private bool isChangeLocation_;

	public DispatchAreaSelectSystem(World world)
		: base(null)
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

	private void DrawButton(Graphics g, int cx, int cy)
	{
	}

	private void DrawButton(Graphics g, int x, int y, int frame, int keyId)
	{
	}

	private void DrawPopup(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawDispatchArea(Graphics g, int cx, int cy)
	{
	}

	private void DrawExplainBox(Graphics g, int cx, int cy)
	{
	}

	public bool CheckDispatch(int xi, int yi, bool isSurvey = false, bool showToast = false)
	{
		return false;
	}

	private bool CheckDispatch(bool isSurvey = false, bool showToast = false)
	{
		return false;
	}

	protected override Rect GetDragRect()
	{
		return null;
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	protected override void OnCursorCellChange(Vector2D<int> oldLoc, Vector2D<int> newLoc)
	{
	}

	public void SetExplorer(Entity explorer, bool isChangeLocation)
	{
	}

	public void CancelExplore(Entity explorer)
	{
	}

	private int GetCost(Entity explorer)
	{
		return 0;
	}

	public static int GetCost(Entity townEntity, int destXi, int destYi, Entity explorer)
	{
		return 0;
	}

	public static bool IsExplorableChip(World world, int xi, int yi)
	{
		return false;
	}

	public static int GetDispatchRange(Entity explorer)
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
