using System;
using kairo.unity.ui;
using main;

namespace game.popupBar;

public abstract class PopupBar : IDisposable
{
	public const int STATE_POPUP = 0;

	public const int STATE_WAIT = 1;

	public const int STATE_POPDOWN = 2;

	public const int DURATION_INFINITE = -1;

	protected const int POPUP_LENGTH = 8;

	protected const int POPDOWN_LENGTH = 8;

	protected static AppData apdat_;

	private int id_;

	public int id => 0;

	public int x { get; set; }

	public int y { get; set; }

	public int bottom { get; set; }

	public int frame { get; protected set; }

	public int stateFrame { get; protected set; }

	public int offsetY => 0;

	public int state { get; private set; }

	protected int StartPopDownFrame => 0;

	protected int MaxFrame => 0;

	public abstract int Category { get; }

	public abstract int Type { get; }

	public abstract int Priority { get; }

	public abstract bool Single { get; }

	public abstract int Width { get; }

	public abstract int Height { get; }

	protected abstract int Duration { get; }

	public abstract bool Emphatic { get; }

	static PopupBar()
	{
	}

	public PopupBar(int id)
	{
	}

	public bool Update()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	public void Drop()
	{
	}

	protected void Popup()
	{
	}

	protected virtual void Wait()
	{
	}

	protected void PopDown()
	{
	}

	public abstract void Draw(Graphics g);

	public abstract void Dispose();

	public abstract bool Equals(PopupBar other);
}
