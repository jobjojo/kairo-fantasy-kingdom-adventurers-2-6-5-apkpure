using System.Collections.Generic;
using data;
using form;
using game.popupBar;
using game.slideBar;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class InfoSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable
{
	private const int EMPHASIZE_LENGTH = 6;

	[NotSerialized]
	private List<SlideBar> slideBars_;

	[NotSerialized]
	private List<PopupBar> popupBars_;

	[NotSerialized]
	private int emphasizeFrame_;

	[NotSerialized]
	private PopupBar emphasizePopupBar_;

	[NotSerialized]
	private int offsetBottom_;

	[NotSerialized]
	private SubForm dialog_;

	[NotSerialized]
	public Entity FocusedEntity;

	public InfoSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public void AddPopupBar(PopupBar popupBar, bool force = false)
	{
	}

	public void AddSlideBar(SlideBar slideBar)
	{
	}

	private void RemovePopupBar(PopupBar popupBar)
	{
	}

	public void DropPopupBar(PopupBar popupBar)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void UpdatePopupBar()
	{
	}

	private void UpdateSlideBar()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawPopupBar(Graphics g)
	{
	}

	private void DrawSlideBar(Graphics g)
	{
	}

	private float GetEmphasizeScale()
	{
		return 0f;
	}

	private float GetEmphasizeOffsetY()
	{
		return 0f;
	}

	public PopupBar SearchPopupBar(int id)
	{
		return null;
	}

	public PopupBar SearchPopupBarTypeOf(int type)
	{
		return null;
	}

	public PopupBar SearchSamePopupBar(PopupBar popupBar)
	{
		return null;
	}

	private int GetPopupBarIndex(PopupBar popupBar)
	{
		return 0;
	}

	public TutorialBar SearchTutorialBar(TutorialData tutorial)
	{
		return null;
	}

	public MissionBar SearchMissionBar(MissionData mission)
	{
		return null;
	}

	public SlideBar SearchSlideBar(int id)
	{
		return null;
	}

	public PopupBar CreateResidentInfo(Entity resident)
	{
		return null;
	}

	public PopupBar CreateFacilityInfo(Entity facility)
	{
		return null;
	}

	public PopupBar CreateMonsterInfo(Entity monster)
	{
		return null;
	}

	public PopupBar CreatePopup(string text, Popup.Header header = null)
	{
		return null;
	}

	public PopupBar CreateTutorialBar(TutorialData tutorial)
	{
		return null;
	}

	public PopupBar CreateMissionBar(string text = "")
	{
		return null;
	}

	public PopupBar CreateAssistCommentBar(string comment)
	{
		return null;
	}

	public SlideBar CreateAttackNoticeBar(Entity town)
	{
		return null;
	}

	public override void OnPause()
	{
	}

	private void OnCameraTouchClick(Vector2D<int> pos)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	private void OnTownAttack(Entity town)
	{
	}

	public int GetTopY()
	{
		return 0;
	}

	public void SetOffsetBottom(int offset)
	{
	}

	private int GetPopupBarsNextId()
	{
		return 0;
	}

	private int GetSlideBarsNextId()
	{
		return 0;
	}

	public static void AddPopup(World world, string text, Popup.Header header = null)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
