using kairo.unity.ecs;
using kairo.unity.ui;

namespace game.slideBar;

public class AttackNoticeBar : SlideBar
{
	public Entity town { get; private set; }

	public override int Category => 0;

	public override int Type => 0;

	public override int Width => 0;

	public override int Height => 0;

	protected override int Duration => 0;

	public AttackNoticeBar(int id, Entity town)
		: base(0)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public override void Dispose()
	{
	}

	public override bool Equals(SlideBar other)
	{
		return false;
	}
}
