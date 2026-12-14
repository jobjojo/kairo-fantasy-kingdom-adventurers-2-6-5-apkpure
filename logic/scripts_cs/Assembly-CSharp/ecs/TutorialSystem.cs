using data;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class TutorialSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem, IPausable
{
	private TutorialData runningTutorial_;

	private int loopCounter_;

	private TextLayout textLayout_;

	private int hitujiXi_;

	private int hitujiYi_;

	private bool executesAllForDebug_;

	public bool isTutorialRunning => false;

	private int hitujiXi => 0;

	private int hitujiYi => 0;

	private int hitujiX => 0;

	private int hitujiZ => 0;

	public bool ExecutesAllForDebug
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public TutorialSystem(World world)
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

	private void InsertHituji()
	{
	}

	private void StartTutorial(TutorialData tutorial)
	{
	}

	private void CompleteTutorial(TutorialData tutorial)
	{
	}

	private TutorialData SearchRunnableTutorial()
	{
		return null;
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawBalloon(Graphics g)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private void ChangeTextLayoutText(bool first)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}
}
