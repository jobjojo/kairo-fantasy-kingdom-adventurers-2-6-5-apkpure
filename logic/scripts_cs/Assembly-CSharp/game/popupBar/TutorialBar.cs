using data;
using kairo.unity.ui;

namespace game.popupBar;

public class TutorialBar : PopupBar
{
	private TutorialData tutorial_;

	private TextLayout textLayout_;

	public override int Category => 0;

	public override int Type => 0;

	public override int Priority => 0;

	public override bool Single => false;

	public override int Width => 0;

	public override int Height => 0;

	protected override int Duration => 0;

	public TutorialData Tutorial => null;

	public override bool Emphatic => false;

	public TutorialBar(int id, TutorialData tutorial)
		: base(0)
	{
	}

	protected override void Wait()
	{
	}

	public void SetSecondText()
	{
	}

	public void ResetTextLayout()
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
