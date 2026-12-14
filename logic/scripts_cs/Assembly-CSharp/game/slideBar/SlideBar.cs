using System;
using kairo.unity.ui;
using main;

namespace game.slideBar;

public abstract class SlideBar : IDisposable
{
	public const int STATE_SLIDE_IN = 0;

	public const int STATE_WAIT = 1;

	public const int STATE_SLIDE_OUT = 2;

	public const int DURATION_INFINITE = -1;

	protected const int SLIDE_IN_LENGTH = 8;

	protected const int SLIDE_OUT_LENGTH = 8;

	protected static AppData apdat_;

	private int id_;

	public int id => 0;

	public int x { get; set; }

	public int y { get; set; }

	public int frame { get; protected set; }

	public int stateFrame { get; protected set; }

	public int state { get; private set; }

	protected int StartPopDownFrame => 0;

	protected int MaxFrame => 0;

	public abstract int Category { get; }

	public abstract int Type { get; }

	public abstract int Width { get; }

	public abstract int Height { get; }

	protected abstract int Duration { get; }

	static SlideBar()
	{
	}

	public SlideBar(int id)
	{
	}

	public bool Update()
	{
		return false;
	}

	protected void SlideIn()
	{
	}

	protected virtual void Wait()
	{
	}

	protected void SlideOut()
	{
	}

	public abstract void Draw(Graphics g);

	private void ChangeState(int state)
	{
	}

	public abstract void Dispose();

	public abstract bool Equals(SlideBar other);
}
