using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;
using model.conquest;

namespace ecs;

public class DungeonConquestSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	private const int HIDE_CONQUEST_MENU_FRAME = 100;

	private int createdConquestsNum_;

	[NotSerialized]
	private Dictionary<int, DungeonConquest> conquestTable_;

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private Conquest focusCoquest_;

	[NotSerialized]
	private int focusCounter_;

	[NotSerialized]
	private List<DungeonConquest> removalConquests_;

	public DungeonConquestSystem(World world)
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

	private void Attack(DungeonConquest conquest, GameObject attacker, GameObject receiver, bool allysAttack)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawDungeon(Graphics g, DungeonConquest conquest)
	{
	}

	private void DrawConquestButton(Graphics g, DungeonConquest conquest)
	{
	}

	private void DrawMembers(Graphics g, DungeonConquest conquest, int x, int y)
	{
	}

	private void DrawHuman(Graphics g, DungeonConquest conquest, GameObject go, int x, int y, int dir, int count)
	{
	}

	private void DrawMonster(Graphics g, GameObject go, int x, int y, int dir)
	{
	}

	private void DrawObjects(Graphics g, DungeonConquest conquest, int x, int y)
	{
	}

	private void DrawEffects(Graphics g, DungeonConquest conquest, int x, int y)
	{
	}

	public void AddConquest(Entity dungeon)
	{
	}

	public void AddConquestTable(DungeonConquest conquest)
	{
	}

	private void ResetConquest(DungeonConquest conquest)
	{
	}

	private bool ReStartEndlessDungeon(DungeonConquest conquest)
	{
		return false;
	}

	private bool IsIllegalParamFriend(GameObject member)
	{
		return false;
	}

	public static bool IsIllegalParamFriend(Entity e)
	{
		return false;
	}

	private void WeakenIllegalFriend(GameObject member)
	{
	}

	public static void WeakenIllegalFriend(Entity e)
	{
	}

	private void PlaceDungeonObjects(DungeonConquest conquest)
	{
	}

	private void PlaceEnemies(DungeonConquest conquest, int stepRate, int ofx, int ofy)
	{
	}

	private void PlaceTreasures(DungeonConquest conquest, int stepRate, int ofx, int ofy)
	{
	}

	public void StartConquest(DungeonConquest conquest)
	{
	}

	private void StartAdvancing(DungeonConquest conquest)
	{
	}

	private void ChangeState(Conquest conquest, int state)
	{
	}

	private void CompleteConquest(DungeonConquest conquest)
	{
	}

	private void CancelConquest(Conquest conquest)
	{
	}

	private void CancelMemberConquest(Entity member)
	{
	}

	private int FireTreasure(DungeonConquest conquest, int treasureDataId)
	{
		return 0;
	}

	private int FireMember(Entity member)
	{
		return 0;
	}

	public Conquest SearchConquest(int conquestId)
	{
		return null;
	}

	public static bool CanJoin(Entity e, bool isFriend = false)
	{
		return false;
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity = null)
	{
	}

	private void OnArrivedAtConquestPlace(Entity e)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	private bool CheckAllMemberArrived(Conquest conquest)
	{
		return false;
	}

	private int CountArrivedMember(Conquest conquest)
	{
		return 0;
	}

	public static int GetMaxMembersNum()
	{
		return 0;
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
