using kairo.unity.surface;
using kairo.unity.ui;

namespace kairo.unity.form;

public class ContentsForm : LibraryFormBase
{
	public delegate TouchComponent AddTouchDelegate(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt);

	public const int STATE_MAIN = 0;

	private int state_;

	private const int FRAME_MAX = 24;

	private int frame_;

	private const int CONTENTS_ICON_UPGRADEPASS = 20260312;

	public ContentsForm(int state)
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public static void DrawButtonUpgrade(Graphics g, int x, int y, int id, AddTouchDelegate method, int joystickID = -1)
	{
	}

	public static void JumpUpgrade()
	{
	}
}
