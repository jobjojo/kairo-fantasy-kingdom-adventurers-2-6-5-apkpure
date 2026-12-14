using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class HighSpeedModeSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	private const int STATE_IDLING = 0;

	private const int STATE_USING = 1;

	private const int STATE_CHARGING = 2;

	private int state_;

	private long usedTimeMillis_;

	private long chargingFinishTimeMillis_;

	[NotSerialized]
	private bool isPush_;

	[NotSerialized]
	private SubForm dialog_;

	[NotSerialized]
	private int frame_;

	private long maxUsableTimeMillis => 0L;

	private int rate => 0;

	private bool isRedZone => false;

	private long remainingChargingTimeMillis => 0L;

	public HighSpeedModeSystem(World world)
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

	private void ChangeState(int state)
	{
	}

	private void ChargeFully()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawButton(Graphics g, int x, int y)
	{
	}

	private void OnTouchEvent(TouchEvent e)
	{
	}

	private void OnButtonDown()
	{
	}

	private void OnButtonUp()
	{
	}

	private int GetRecoveryCost()
	{
		return 0;
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
