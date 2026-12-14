using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class PopupSystem
{
	private static PopupSystem instance_;

	private const int MAX_POPUPS = 32;

	private static AppData apdat_;

	private int numActive_;

	private Popup[] popups_;

	private int creationCount_;

	private Vector<Popup> sortBuffer_;

	static PopupSystem()
	{
	}

	private PopupSystem()
	{
	}

	public static PopupSystem GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public int CreatePopup(Popup.Type type, int chara, string message, bool infinitely = false, string args = "", params object[] objs)
	{
		return 0;
	}

	private bool ExistSameMessagePopup(string message)
	{
		return false;
	}

	private void ActivatePopup(int index)
	{
	}

	private void DeactivePopup(int index)
	{
	}

	public void RemovePopup(Popup.Type type)
	{
	}

	public void RemovePopup(string message)
	{
	}

	private int GetDisplayLength(Popup popup)
	{
		return 0;
	}

	private void UpdateTextLayouts(Popup popup)
	{
	}

	public void Update()
	{
	}

	public int GetPopupsNum()
	{
		return 0;
	}

	public void Draw(Graphics g, int bottom)
	{
	}

	private Popup SearchPopup(int id)
	{
		return null;
	}

	public void RemoveAllInfinityPopups()
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
