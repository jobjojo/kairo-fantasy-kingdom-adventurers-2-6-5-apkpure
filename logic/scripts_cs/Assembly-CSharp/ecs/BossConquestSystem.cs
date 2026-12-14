using System.Collections.Generic;
using System.Collections.ObjectModel;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;
using model.conquest;

namespace ecs;

public class BossConquestSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	private const int HIDE_CONQUEST_MENU_FRAME = 100;

	private int createdBossConquestsNum_;

	[NotSerialized]
	private Dictionary<int, BossConquest> bossConquestTable_;

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private Conquest focusCoquest_;

	[NotSerialized]
	private int focusCounter_;

	public ReadOnlyCollection<BossConquest> conquests => null;

	public BossConquestSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public void AddConquest(Entity boss)
	{
	}

	private void ResetConquest(BossConquest conquest)
	{
	}

	public void StartConquest(BossConquest conquest)
	{
	}

	private void StartBossBattle(Conquest conquest)
	{
	}

	private void CompleteConquest(BossConquest conquest)
	{
	}

	public void CancelConquest(Conquest conquest)
	{
	}

	public void CancelMemberConquest(Entity member)
	{
	}

	public void ChangeState(Conquest conquest, int state)
	{
	}

	public Conquest SearchConquest(int conquestId)
	{
		return null;
	}

	public Conquest SearchConquest(Entity boss)
	{
		return null;
	}

	public Conquest SearchConquest(AreaData areaData)
	{
		return null;
	}

	public int CountChallengeAbleConquest()
	{
		return 0;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawConquestButton(Graphics g, BossConquest conquest)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private void OnBossFound(Entity entity)
	{
	}

	private void OnArrivedAtConquestPlace(Entity e)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	private void OnBossConquestVictory(BossConquest conquest)
	{
	}

	private void OnBossConquestDefeat(BossConquest conquest)
	{
	}

	public static List<int> ChoiceFollowerIdsRandomly(AreaData areaData)
	{
		return null;
	}

	public static List<int> GetFollowerIdsGuerrilla(SpecialBossData spBoss)
	{
		return null;
	}

	private int CountArrivedMember(Conquest conquest)
	{
		return 0;
	}

	private bool CheckAllMemberArrived(Conquest conquest)
	{
		return false;
	}

	public static int GetMaxMembersNum()
	{
		return 0;
	}

	private bool ExistsStartedConquest()
	{
		return false;
	}

	public void FixConquestsTownId(List<(int oldTownId, int newTownId)> fixedTownIds)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
