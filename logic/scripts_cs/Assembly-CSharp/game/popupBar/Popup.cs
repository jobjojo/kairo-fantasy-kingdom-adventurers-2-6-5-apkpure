using kairo.unity.ui;

namespace game.popupBar;

public class Popup : PopupBar
{
	public class Header
	{
		public int ResId { get; private set; }

		public int SebId { get; private set; }

		public int ImgId { get; private set; }

		public int Width { get; set; }

		public Header(int resId, int sebId, int imgId)
		{
		}
	}

	private TextLayout textLayout_;

	private Header header_;

	public override int Category => 0;

	public override int Type => 0;

	public override int Priority => 0;

	public override bool Single => false;

	public override int Width => 0;

	public override int Height => 0;

	protected override int Duration => 0;

	public override bool Emphatic => false;

	public Popup(int id, string text, Header header = null)
		: base(0)
	{
	}

	protected override void Wait()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public override void Dispose()
	{
	}

	public override bool Equals(PopupBar other)
	{
		return false;
	}
}
