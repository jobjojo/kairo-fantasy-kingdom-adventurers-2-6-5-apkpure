using java.io;
using kairo.unity.ui;

namespace game;

public class Popup
{
	public enum Type
	{
		Assist = 0,
		Mail = 1,
		NewFindResearch = 2,
		Customer = 3,
		ReturnTown = 4
	}

	public const int EnterLength = 8;

	public const int LeaveLength = 8;

	public const int WaitLength = 64;

	public const int NewLineLength = 10;

	public const int DisplayLength = 80;

	public const int Width = 233;

	public const int Height = 24;

	public Type type_;

	public int id_;

	public int chara_;

	public int offY_;

	public int frame_;

	public int line_;

	public bool infinitely_;

	public string args_;

	public object[] objs_;

	public TextLayout[] textLays_;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
