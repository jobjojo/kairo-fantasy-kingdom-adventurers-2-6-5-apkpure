using System.Collections.Generic;
using UnityEngine;
using java.util;
using kairo.unity.type;

namespace kairo.unity.ui;

public static class KeyConfig
{
	private static readonly bool BUTTON_LOG;

	public const int KEYBOARD_TYPE_QWERTY = 0;

	public const int KEYBOARD_TYPE_AZERTY = 1;

	public const int KEYBOARD_TYPE_QWERTZ = 2;

	public const int KEYBOARD_TYPE_DVORAK = 3;

	public const int KEYBOARD_TYPE_END = 4;

	internal static int keyboardType_;

	public static readonly string[] keyboadTypeNames_;

	private const string PREF_KEYCONFIG_KEYBOARD_TYPE = "_keyconfig_keyboard_type";

	public const int KEYBOARD_NUMBER_104 = 0;

	public const int KEYBOARD_NUMBER_109 = 1;

	public const int KEYBOARD_NUMBER_END = 2;

	internal static int keyboardNumber_;

	public static readonly string[] keyboadNumberNames_;

	private const string PREF_KEYCONFIG_KEYBOARD_NUMBER = "_keyconfig_keyboard_number";

	public const int COMMAND_UP = 0;

	public const int COMMAND_LEFT = 1;

	public const int COMMAND_DOWN = 2;

	public const int COMMAND_RIGHT = 3;

	public const int COMMAND_SELECT = 4;

	public const int COMMAND_CANSEL = 5;

	public const int COMMAND_SOFT1 = 6;

	public const int COMMAND_SOFT2 = 7;

	public const int COMMAND_SOFT3 = 8;

	public const int COMMAND_SOFT4 = 9;

	public const int COMMAND_ZOOMIN = 10;

	public const int COMMAND_ZOOMOUT = 11;

	public const int COMMAND_X = 12;

	public const int COMMAND_Y = 13;

	public const int COMMAND_MENU = 14;

	public const int COMMAND_CURSOR = 15;

	public const int COMMAND_RESET = 16;

	internal const int INDEX_COMMAND = 0;

	internal const int INDEX_NAME = 1;

	internal const int INDEX_KEY = 2;

	internal const int INDEX_IMMUTABLE = 3;

	internal const int INDEX_PREF = 4;

	internal static object[][] configTable_;

	internal static readonly KeyCode[][] defaultTable_;

	private static Vector<int[]> keyPressDraw_;

	private const int COLOR_BLACK = -14803426;

	private const int COLOR_WHITE = -1;

	internal const int KEYGUIDE_MENU_KEYCONFIGOPEN = 2607310;

	private static readonly Dictionary<KeyCode, string> keycodeNames_;

	internal const int KEY_TRIGGER_PRESS = 0;

	internal const int KEY_TRIGGER_DOWN = 1;

	internal const int KEY_TRIGGER_UP = 2;

	internal const int DRAWKEY_LAYER_SINGLE = 0;

	internal const int DRAWKEY_LAYER_IMMUTABLE = 1;

	internal const int DRAWKEY_LAYER_ALL = 2;

	private static KeyCode[] returnKeyCodes_;

	private const int KEY_DRAW_COMMAND = 0;

	private const int KEY_DRAW_REGISTER = 1;

	private const int KEY_DRAW_DISP = 2;

	private const int KEY_DRAW_LIFE = 3;

	private const int KEY_DRAW_MODE = 4;

	private const int KEY_DRAW_MAX = 5;

	private static int[] convertButton2CommandKey;

	internal static void SetKeySetting(int command, KeyCode key, bool save, bool autoSwap)
	{
	}

	internal static KeyCode GetKeySetting(int command)
	{
		return KeyCode.None;
	}

	internal static bool CheckKeyName(KeyCode keyCode)
	{
		return false;
	}

	internal static string GetKeyName(KeyCode keyCode)
	{
		return null;
	}

	internal static bool IsAvailableKey(KeyCode keyCode)
	{
		return false;
	}

	internal static bool IsDpadKey(KeyCode keyCode, bool includeConfigKey = true)
	{
		return false;
	}

	internal static bool IsPressKeys(int command, int keyTrigger = 0)
	{
		return false;
	}

	internal static bool IsPressUp()
	{
		return false;
	}

	internal static bool IsPressDown()
	{
		return false;
	}

	internal static bool IsPressLeft()
	{
		return false;
	}

	internal static bool IsPressRight()
	{
		return false;
	}

	internal static bool IsPressKeyZoomin()
	{
		return false;
	}

	internal static bool IsPressKeyZoomout()
	{
		return false;
	}

	internal static bool IsPressX()
	{
		return false;
	}

	internal static bool IsPressY()
	{
		return false;
	}

	internal static bool IsPressDownCursormode()
	{
		return false;
	}

	internal static KeyCode GetCommandKeyCode(int commandKey, int layer = 0)
	{
		return KeyCode.None;
	}

	internal static KeyCode[] GetCommandKeyCodes(int commandKey, int layer = 2)
	{
		return null;
	}

	internal static string GetCommandKeyName(int commandKey)
	{
		return null;
	}

	internal static void UpdateDispCommandKey()
	{
	}

	internal static void UpdateLifeCommandKey(int commandKey)
	{
	}

	internal static int GetCommandKeyPressAlpha(int commandKey, int registerID, int dispMode)
	{
		return 0;
	}

	internal static void DrawKeysSwitching(Graphics g, KeyCode[] keyCodes, float dx, float dy, int frame, int maxFrame)
	{
	}

	internal static void DrawKeysLineup(Graphics g, KeyCode[] keyCodes, float dx, float dy, float next)
	{
	}

	internal static int GetDrawSizeCommandKey(int commandKey, int layer = 0)
	{
		return 0;
	}

	internal static int GetDrawSizeCommandKeys(int commandKey, int layer = 2)
	{
		return 0;
	}

	internal static int GetDrawSizeKeyCode(KeyCode keyCode)
	{
		return 0;
	}

	internal static int GetDrawSizeKeyValue(string keyValue)
	{
		return 0;
	}

	internal static void DrawCommandKey(Graphics g, int commandKey, float dx, float dy, int layer = 0, int registerID = -1, int dispMode = 1)
	{
	}

	internal static void DrawCommandKeys(Graphics g, int commandKey, float dx, float dy, int layer = 2, int dispMode = 2)
	{
	}

	internal static void DrawKey(Graphics g, KeyCode keyCode, float dx, float dy, bool noneDraw = false, int alpha = 255, bool centring = true)
	{
	}

	private static void _drawKeySeb(Graphics g, float dx, float dy, int sebFrame, int sebLayer, float sebScale, bool buttonBG)
	{
	}

	private static void _drawKeyTexts(Graphics g, float dx, float dy, string[] keyValues, bool centring)
	{
	}

	private static int _drawKeyText(Graphics g, float dx, float dy, string keyValue)
	{
		return 0;
	}

	internal static int GetButton2CommandKey(int buttonNum)
	{
		return 0;
	}

	internal static int GetKeycode2Command(KeyCode keyCode)
	{
		return 0;
	}

	internal static void DefaultKeyConfig()
	{
	}

	private static void SaveKeyConfig()
	{
	}

	private static void LoadKeyConfig()
	{
	}

	internal static void DeleteKeyConfig()
	{
	}

	public static void InitKeyboard(JLocale locale)
	{
	}

	private static bool LoadKeyboard(JLocale locale)
	{
		return false;
	}

	public static void ResetKeyboard()
	{
	}

	public static void ResetKeyboard(int keyboardType, int keyboardNumber)
	{
	}

	public static void SetKeyboardType(int keyboardType, bool save = true)
	{
	}

	public static int GetKeyboardType()
	{
		return 0;
	}

	public static string GetKeyboardNames(int type)
	{
		return null;
	}

	public static string GetKeyboardName()
	{
		return null;
	}

	private static void SaveKeyboardType()
	{
	}

	private static int LoadKeyboardType()
	{
		return 0;
	}

	internal static bool IsChangeKeyboardType()
	{
		return false;
	}

	internal static void DrawKeyboardType(Graphics g, float dx, float dy, int type)
	{
	}

	public static void SetKeyboardNumber(int keyboardNumber, bool save = true)
	{
	}

	public static int GetKeyboardNumber()
	{
		return 0;
	}

	public static void ChangeKeyboardNumber()
	{
	}

	public static string GetKeyboardNumberNames(int type)
	{
		return null;
	}

	public static string GetKeyboardNumberName()
	{
		return null;
	}

	private static void SaveKeyboardNumber()
	{
	}

	private static int LoadKeyboardNumber()
	{
		return 0;
	}

	internal static void DrawKeyboardNumber(Graphics g, float dx, float dy, Point mousePos)
	{
	}
}
