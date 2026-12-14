using System;
using System.Collections.Generic;
using UnityStandardAssets.ImageEffects;
using ext.util;
using java.lang;
using kairo.unity.ad;
using kairo.unity.graphics;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;
using util;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private struct DecorateObj
	{
		public int id;

		public int type;

		public int x;

		public int y;

		public int frame;

		public int vx;

		public int vy;
	}

	private const int STATE_BOOT = 0;

	private const int STATE_LOAD = 1;

	private const int STATE_REGIST = 2;

	private const int STATE_ERROR = 3;

	private const int STATE_BLUR_OUT = 4;

	private const int STATE_TITLE_IN = 5;

	private const int STATE_MENU = 6;

	private const int STATE_START_AD = 7;

	private const int STATE_AD = 8;

	private const int STATE_START_LOAD2 = 9;

	private const int STATE_LOAD2 = 10;

	private const int STATE_ATLAS = 11;

	private const int STATE_FADE_OUT = 12;

	private static readonly int[][] SOFT_LABELS;

	private const int RESLOAD_SEB_INDICATOR = 0;

	private const int DLGID_EXIT = 98;

	private const int DLGID_SITE = 97;

	private const int DLGID_SAVE_RESTORE = 96;

	private const int DECO_OBJ_TYPE_BIRD = 0;

	private const int DECO_OBJ_TYPE_LEAF = 1;

	private const int DECO_OBJ_TYPE_HUMAN = 2;

	private int state_;

	private int selMenu_;

	private int frame_;

	private int frame2_;

	private int loop_;

	private int loopCounter_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private int loadingCount_;

	private int loadedCount_;

	private int maxLoadCount_;

	private int atlasLoadingCount_;

	private int maxAtlasCount_;

	private byte[] regist_;

	private string error_;

	private string name_;

	private int gender_;

	private int wait_;

	private int darkAlpha_;

	private int logoY_;

	private int menuY_;

	private long oldUpdateTime_;

	private Exception e_;

	private Vector2D<int>[] cloudPositions_;

	private Offscreen offscreen_;

	private UnityStandardAssets.ImageEffects.Blur blur_;

	private JThread th_;

	private JThread adThread_;

	private ResourceManager resLoad_;

	private ResourceManager resTitle_;

	private InterstitialAd interstitial_;

	private bool isFirstGame_;

	private Rect decoActiveArea_;

	private List<DecorateObj> birds_;

	private List<DecorateObj> leaf_;

	private Vector2D leafWind_;

	private int leafWindFrame_;

	private List<DecorateObj> humans_;

	public BootForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private byte[] BackupMethod()
	{
		return null;
	}

	private void LoadResources()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public bool _update()
	{
		return false;
	}

	public void PlayBgm()
	{
	}

	private bool StartGame(string name, int gender)
	{
		return false;
	}

	private void NewGame(int map, string name, int gender)
	{
	}

	private void LoadGame(byte[] data = null)
	{
	}

	private bool ContinueGame()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private void DrawMenuButton(Graphics g, string str, int index, int x, int y)
	{
	}

	public void DrawBottomBar(Graphics g, int x, int y)
	{
	}

	private void Load()
	{
	}

	private void Load2()
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	public void Run()
	{
	}

	private void InitDecoObject()
	{
	}

	private void UpdateDecoObject()
	{
	}

	private DecorateObj GenerateObjBird(bool init)
	{
		return default;
	}

	private DecorateObj GenerateObjLeaf(bool init)
	{
		return default;
	}

	private DecorateObj GenerateObjHuman(bool init)
	{
		return default;
	}

	private void DrawDecoObject(Graphics g, int type)
	{
	}

	public bool CheckViewArea(int x = 0, int y = 0, int corrX = 0, int corrY = 0)
	{
		return false;
	}

	public bool CheckViewAreaX(int x = 0, int corrX = 0)
	{
		return false;
	}

	public bool CheckViewAreaY(int y = 0, int corrY = 0)
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
