using kairo.unity.ui;

namespace game.popupBar;

public class AssistCommentBar : PopupBar
{
	public string comment { get; private set; }

	public override int Category => 0;

	public override int Type => 0;

	public override int Priority => 0;

	public override bool Single => false;

	public override int Width => 0;

	public override int Height => 0;

	protected override int Duration => 0;

	public override bool Emphatic => false;

	public AssistCommentBar(int id, string comment)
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
