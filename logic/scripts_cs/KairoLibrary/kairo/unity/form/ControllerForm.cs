using UnityEngine;
using kairo.unity.surface;
using kairo.unity.type;
using kairo.unity.ui;

namespace kairo.unity.form;

public class ControllerForm : LibraryFormBase
{
	public delegate TouchComponent AddTouchDelegate(kairo.unity.ui.Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt);

	public const int STATE_CURSOR_EXPLAIN = 0;

	public const int STATE_KEYBOARD_TYPE = 1;

	public const int STATE_KEY_CONFIG = 2;

	private int state_;

	private int subState_;

	private static bool dispExplain;

	private static int FRAME_MAX;

	private int frame_;

	private int angle_;

	private const int PAGE_KEYBOARD = 0;

	private const int PAGE_GAMEPAD = 1;

	private const int PAGE_END = 2;

	private int page_;

	private const int COLOR_BLACK = -14803426;

	private const int COLOR_SLOT_FRAME = -12361349;

	private const int COLOR_SLOT_SELECT = -13584916;

	private KeyCode keyOld_;

	private KeyCode keyNew_;

	private string warningMessage_;

	private DialogForm dialogForm_;

	private Point mousePos_;

	private const string SOFTLABEL_BACK = "戻る";

	private const string SOFTLABEL_RESET = "リセット";

	private const string SOFTLABEL_REMOVE = "解除";

	private const string SOFTLABEL_NUMBER = "104/109";

	private const string CURSOR_MODE_EXPLAIN_NEW = "<btn=10>ボタンを押すとカーソルモードになります。<br><btn=16,1>/<btn=29,0>でカーソルを移動して<br><btn=3>/<btn=0>ボタンで選択できるよ。<br>もう一度、<btn=10>ボタンを押すと元に戻ります。";

	private const string CURSOR_MODE_EXPLAIN = "<btn=10>ボタンを押すとカーソルモードになります。<br><btn=16,1>/<btn=29,0>でカーソルを移動して<br><btn=3>/<btn=0>ボタンでタッチしたのと同じ動きをするよ<br>もう一度、<btn=10>ボタンを押すと元に戻ります。";

	private const string KEYCONFIG_RESET_QUESTION = "キー設定をリセットしてもよろしいですか？";

	private const string KEYCONFIG_RESET_OK = "キー設定をリセットしました。";

	private const string KEYCONFIG_TITLE = "キーボード";

	private const string KEYCONFIG_BUTTON_NG = "このキーは使用できません";

	private const string KEYCONFIG_BUTTON_READY = "変更したいキーを押してください。";

	private const string KEYCONFIG_BUTTON_ONEMORE = "もう一度同じキーを押してください。<br>(違うキーを押すとキャンセルします)";

	private const int CONTROLLER_ICON_KEYBOARDCONFIG = 20250905;

	private const int CONTROLLER_ARROW_KEYBOARDMAPPING_L = 20260114;

	private const int CONTROLLER_ARROW_KEYBOARDMAPPING_R = 20260115;

	public static void StartExplain()
	{
	}

	public ControllerForm(int state)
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

	public override void Draw(kairo.unity.ui.Graphics g)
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

	private void SetState(int state)
	{
	}

	private void SetSoftLabel_KeyConfig()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	internal void OnTouchSwitch(int type, int v, TouchEvent e)
	{
	}

	public static void DrawButton(kairo.unity.ui.Graphics g, int x, int y, int id, AddTouchDelegate method, int joystickID = -1, int commandKey = -1, int dispMode = 1)
	{
	}

	public static void OpenKeyboardConfig()
	{
	}
}
