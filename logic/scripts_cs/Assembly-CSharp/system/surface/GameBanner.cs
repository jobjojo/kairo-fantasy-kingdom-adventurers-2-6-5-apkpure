using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using surface;

namespace system.surface;

public class GameBanner : SurfaceBase
{
	internal static GameBanner instance_;

	internal IApplication app_;

	internal Canvas canvas_;

	internal TouchEffectManager effMan_;

	internal static Image image_;

	internal static readonly string[] FILENAMES;

	internal int current_;

	internal long currentBeginTime_;

	internal long showBeginTime_;

	internal JRandom random_;

	internal bool useAdmob_;

	internal string friendBanner_;

	private GameBanner()
	{
	}

	public static GameBanner GetInstance()
	{
		return null;
	}

	public override bool IsGameSurface()
	{
		return false;
	}

	protected override void OnTouchEvent(TouchEvent evt)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public override void RotateClear()
	{
	}

	internal void Load()
	{
	}

	internal void Unload()
	{
	}

	internal bool Visible()
	{
		return false;
	}
}
