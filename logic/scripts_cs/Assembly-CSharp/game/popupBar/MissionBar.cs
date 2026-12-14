using data;
using kairo.unity.ui;

namespace game.popupBar;

public class MissionBar : PopupBar
{
	private string text_;

	public override int Category => 0;

	public override int Type => 0;

	public override int Priority => 0;

	public override bool Single => false;

	public override int Width => 0;

	public override int Height => 0;

	protected override int Duration => 0;

	public override bool Emphatic => false;

	public MissionData Mission => null;

	public MissionBar(int id, string text)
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
