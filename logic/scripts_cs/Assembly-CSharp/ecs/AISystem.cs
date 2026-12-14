using System.Collections.Generic;
using data;
using ext.lua;
using ext.util;
using java.io;
using kairo.unity.ai.pathfinding;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;
using model.battle;

namespace ecs;

public class AISystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	public const int SCR_MOVE = 0;

	public const int SCR_MOVE_ROUTE = 2;

	public const int SCR_ROTATE = 4;

	public const int SCR_STATE = 5;

	public const int SCR_REMOVE = 6;

	public const int SCR_WAIT = 7;

	public const int SCR_ACTION = 8;

	public const int SCR_FUKIDASHI = 9;

	public const int SCR_QUEUE = 10;

	public const int SCR_FLAG_ON = 11;

	public const int SCR_FLAG_OFF = 12;

	public const int SCR_RETURN = 13;

	public const int SCR_VISIT_ACITON = 14;

	public const int SCR_RETURN_QUEUE = 15;

	public const int SCR_SLEEP = 16;

	public const int SCR_WAKE_UP = 17;

	public const int SCR_GATHER = 18;

	public const int SCR_CHANGE_ANIME = 19;

	public const int SCR_PICK_UP = 20;

	public const int SCR_DROP_OFF = 21;

	public const int SCR_LIFT = 22;

	public const int SCR_PHASE = 23;

	public const int SCR_MOVE_ATTACK_ROUTE = 24;

	public const int SCR_CLIMB = 25;

	public const int SCR_EXP = 26;

	public const int SCR_FADE_IN = 27;

	public const int SCR_FADE_OUT = 28;

	public const int SCR_SKILL = 29;

	public const int SCR_EQUIP_EXP = 30;

	public const int SCR_FLY = 31;

	public const int SCR_PLAY_ANIME = 32;

	public static readonly string[] SCRIPT_NAMES;

	private int frame_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private Subset residents_;

	[NotSerialized]
	private Subset monsters_;

	[NotSerialized]
	private LuaScript script_;

	[NotSerialized]
	private VehicleRentalSystem vehicleRentalSystem_;

	private static List<int[]> lines_;

	public AISystem(World world)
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

	private void Update(Entity e)
	{
	}

	private int FlyToTown(Entity e)
	{
		return 0;
	}

	public static int FireProjectile(Entity projectile, Vector3 start, Vector3 end, int speed, Entity parent = null, bool anim = false, SkillData skill = null)
	{
		return 0;
	}

	private void ToNextState(Entity e, int phase = 0)
	{
	}

	private void ToNextStateImmediate(Entity e, int phase = 0)
	{
	}

	private bool CanBattle(Entity e)
	{
		return false;
	}

	private bool SearchAndBattle(Entity e)
	{
		return false;
	}

	public bool StartBattle(Entity ally, Entity enemy)
	{
		return false;
	}

	private bool SearchAndRescue(Entity e)
	{
		return false;
	}

	private bool SearchAndRecovery(Entity e)
	{
		return false;
	}

	private Rect GetTownRectInRadius(Entity entity)
	{
		return null;
	}

	public static bool Script(Entity ent)
	{
		return false;
	}

	public static void ChangeState(Entity e, int state, int phase = 0)
	{
	}

	public static void ChangeWeaponImage(Entity e, EquipData weapon)
	{
	}

	public static void ChangeWeaponImage(Entity e, int weaponId)
	{
	}

	public static void ChangeShieldImage(Entity e, EquipData shield)
	{
	}

	public static void ChangeShieldImage(Entity e, int shieldId)
	{
	}

	private static bool ScrMoveRoute(Entity ent, int[] scr)
	{
		return false;
	}

	private static bool ScrMoveAttackRoute(Entity ent, int[] scr)
	{
		return false;
	}

	private static bool ScrMove(Entity ent, int[] scr)
	{
		return false;
	}

	public static bool Move(World world, Entity ent, float x, float y, float rapid = 0f)
	{
		return false;
	}

	public static bool MoveBase(World world, Entity ent, float x, float y, float rapid)
	{
		return false;
	}

	public static bool MoveVertical(World world, Entity ent, float y, float rapid = 0f)
	{
		return false;
	}

	public static bool MoveVerticalBase(World world, Entity ent, float y, float rapid = 0f)
	{
		return false;
	}

	public static float GetMoveSpeed(World world, Entity e)
	{
		return 0f;
	}

	private static bool IsSpeedAffectedByChip(Entity e)
	{
		return false;
	}

	public static bool CanMoveInAir(Entity e)
	{
		return false;
	}

	private static bool ScrChangeState(Entity ent, int[] scr)
	{
		return false;
	}

	private static bool ScrChangePhase(Entity ent, int[] scr)
	{
		return false;
	}

	private static bool ScrWait(Entity ent, int[] scr)
	{
		return false;
	}

	private static bool ScrSleep(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrFukidashi(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrQueue(Entity e, int[] scr)
	{
		return false;
	}

	private static TerrainData GetTerrainData(Entity chip)
	{
		return null;
	}

	private static bool CanGatherChip(Entity e)
	{
		return false;
	}

	private static bool ScrGather(Entity e, int[] scr)
	{
		return false;
	}

	public static bool ScrChangeAnime(Entity e, int[] scr)
	{
		return false;
	}

	public static bool ScrPickUp(Entity e, int[] scr)
	{
		return false;
	}

	public static bool PickUp(Entity e, int liftNum, bool changeAnime = true)
	{
		return false;
	}

	public static bool ScrDropOff(Entity e, int[] scr)
	{
		return false;
	}

	public static bool DropOff(Entity e)
	{
		return false;
	}

	private static bool ScrLift(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrRotate(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrClimb(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrFlagOn(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrFlagOff(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrExp(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrReturnQueue(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrFadeIn(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrFadeOut(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrSkill(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrEquipExp(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrFly(Entity e, int[] scr)
	{
		return false;
	}

	private static bool ScrPlayAnime(Entity e, int[] scr)
	{
		return false;
	}

	private static Vector2D<int> SearchTownhallPosition(Entity e, bool center = true)
	{
		return null;
	}

	public static bool MoveStart(Entity ent, NodeGraph graph, int toX, int toY, int rapid, int offset, bool abort = false)
	{
		return false;
	}

	public static List<int[]> _MoveStart(World world, NodeGraph graph, int startX, int startY, int goalX, int goalY, int dir, int offset, int chipOfX, int chipOfY, bool abort = false)
	{
		return null;
	}

	public static List<int[]> MakeRoute(World world, int startX, int startY, int goalX, int goalY, int chipOfX, int chipOfY, Node[] way)
	{
		return null;
	}

	private bool IsSleepTime()
	{
		return false;
	}

	public static void WakeUpAndKeep(Entity e, int keepFrame)
	{
	}

	private static void WakeUp(Entity e)
	{
	}

	private void Sleep(Entity e)
	{
	}

	public static void RemoveResident(Entity e, bool destroy = true, bool returnEquips = true, bool returnSkills = true, HumanDiedEventArgs.DiedReason reason = HumanDiedEventArgs.DiedReason.EndOfLife)
	{
	}

	public static bool CanRemoveResident(Entity e)
	{
		return false;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private static void ChangeShoesImage(Entity e)
	{
	}

	private void ChangeShadowImage(Entity e)
	{
	}

	public void MoveToFrontOf(Entity entity, int xi, int yi, int dir)
	{
	}

	public void MoveTo(Entity entity, int xi, int yi, int dir)
	{
	}

	private void MoveRoute(Entity entity, int xi, int yi)
	{
	}

	private void DownLadder(Entity e)
	{
	}

	private static bool UseTeleportIfSatisfyConditions(Entity e, int xi, int yi)
	{
		return false;
	}

	private void OnCellChange(Entity e, int oldCellKey)
	{
	}

	private void OnProjectileImpact(Entity entity)
	{
	}

	private void OnChangeMonth(int oldMonth, int newMonth)
	{
	}

	public void OnChangeHour(int oldHour, int newHour)
	{
	}

	private void OnArrivedAtQueue(Entity entity)
	{
	}

	private void OnBillingCall(Entity sender, Entity receiver)
	{
	}

	private void OnKingCall(Entity sender, Entity receiver)
	{
	}

	private void OnResearchCompleted(Entity receiver)
	{
	}

	private void OnConquestStartAdvance(Entity receiver)
	{
	}

	private void OnAttack(AttackResult<Entity>[] results)
	{
	}

	private void OnCure(CureResult<Entity>[] results)
	{
	}

	private void OnHumanDown(Entity human, Entity attacker)
	{
	}

	private void OnChipDown(Entity chip, Entity attacker)
	{
	}

	private void OnArrivedAtNextCell(Entity e1, Entity e2)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnSetSkill(SetSkillEventArgs args)
	{
	}

	private void OnRemovedSkill(RemovedSkillEventArgs args)
	{
	}

	private static bool DecideTalking(Entity e)
	{
		return false;
	}

	private static bool DecideRaid(Entity e)
	{
		return false;
	}

	private static bool DecideGathering(Entity e)
	{
		return false;
	}

	private static bool DecideRepairing(Entity e)
	{
		return false;
	}

	private static bool DecideFarming(Entity e)
	{
		return false;
	}

	private static bool DecideCapturingAnimal(Entity e)
	{
		return false;
	}

	private static bool DecideBreeding(Entity e)
	{
		return false;
	}

	private static bool DecideCollecting(Entity e)
	{
		return false;
	}

	private static bool DecideTreasureAnalysing(Entity e)
	{
		return false;
	}

	private static bool DecideShopping(Entity e)
	{
		return false;
	}

	private static bool DecideWastelandRestoring(Entity e)
	{
		return false;
	}

	private static bool DecideScouting(Entity e)
	{
		return false;
	}

	private static bool DecideUseFurniture(Entity e)
	{
		return false;
	}

	private static bool DecideUseOutdoorFacility(Entity e)
	{
		return false;
	}

	private static void DecideNextState(Entity e)
	{
	}

	private static void GiveExpToHuman(Entity e, int paramId, int exp)
	{
	}

	private static void UpdateWastelandParam(Entity chip, TerrainData terrainData)
	{
	}

	private static IEnumerable<Entity> SearchFacilitiesCanReachFromBarrierEntrance(Entity e, MapChipData data)
	{
		return null;
	}

	private void DropGatherableIfCarrying(Entity e)
	{
	}

	private static int GetLiftImg(Entity subject)
	{
		return 0;
	}

	private static void GetOn(Entity e, int vehicleDataId)
	{
	}

	private static void GetOff(Entity e)
	{
	}

	public static bool IsOnVehicle(Entity e)
	{
		return false;
	}

	public void Pause(bool pauseStatus)
	{
	}

	private void UpdateMonster(Entity e)
	{
	}

	private void EnterStateMonster(Entity e)
	{
	}

	private void UpdateStateMonster(Entity e)
	{
	}

	private void ExitStateMonster(Entity e)
	{
	}

	private void EnterMonsterNone(Entity e)
	{
	}

	private void UpdateMonsterNone(Entity e)
	{
	}

	private void ExitMonsterNone(Entity e)
	{
	}

	private void EnterMonsterSleep(Entity e)
	{
	}

	private void UpdateMonsterSleep(Entity e)
	{
	}

	private void ExitMonsterSleep(Entity e)
	{
	}

	private void EnterMonsterPatrol(Entity e)
	{
	}

	private void UpdateMonsterPatrol(Entity e)
	{
	}

	private void ExitMonsterPatrol(Entity e)
	{
	}

	private void EnterMonsterBattle(Entity e)
	{
	}

	private void UpdateMonsterBattle(Entity e)
	{
	}

	private void ExitMonsterBattle(Entity e)
	{
	}

	private void EnterMonsterAttack(Entity e)
	{
	}

	private void UpdateMonsterAttack(Entity e)
	{
	}

	private void ExitMonsterAttack(Entity e)
	{
	}

	private void EnterMonsterIdle(Entity e)
	{
	}

	private void UpdateMonsterIdle(Entity e)
	{
	}

	private void ExitMonsterIdle(Entity e)
	{
	}

	private void EnterMonsterCarried(Entity e)
	{
	}

	private void UpdateMonsterCarried(Entity e)
	{
	}

	private void ExitMonsterCarried(Entity e)
	{
	}

	private void EnterMonsterRecovery(Entity e)
	{
	}

	private void UpdateMonsterRecovery(Entity e)
	{
	}

	private void ExitMonsterRecovery(Entity e)
	{
	}

	private void AbortAttack(Entity e)
	{
	}

	private static bool IsAttackTarget(Entity facility, Entity targetTown)
	{
		return false;
	}

	private void UpdateResident(Entity e)
	{
	}

	private bool CanChangeToRecoveryState(Entity e)
	{
		return false;
	}

	private Entity SearchAvailableRecoveryHpFacility(Entity e)
	{
		return null;
	}

	private Entity GetHighestPriorityFacility(IEnumerable<Entity> facilities)
	{
		return null;
	}

	private IEnumerable<Entity> SearchAvailableRecoveryHpFacilities(Entity e)
	{
		return null;
	}

	private void UpdateSweat(Entity e)
	{
	}

	private void EnterStateResident(Entity e)
	{
	}

	private void UpdateStateResident(Entity e)
	{
	}

	private void ExitStateResident(Entity e)
	{
	}

	private void EnterThinking(Entity e)
	{
	}

	private void UpdateThinking(Entity e)
	{
	}

	private void ExitThinking(Entity e)
	{
	}

	private void EnterWander(Entity e)
	{
	}

	private void UpdateWander(Entity e)
	{
	}

	private void ExitWander(Entity e)
	{
	}

	private void EnterGather(Entity e)
	{
	}

	private void UpdateGather(Entity e)
	{
	}

	private void ExitGather(Entity e)
	{
	}

	private void EnterLift(Entity e)
	{
	}

	private void UpdateLift(Entity e)
	{
	}

	private void ExitLift(Entity e)
	{
	}

	private void EnterGoHome(Entity e)
	{
	}

	private void UpdateGoHome(Entity e)
	{
	}

	private void ExitGoHome(Entity e)
	{
	}

	private void EnterSleeping(Entity e)
	{
	}

	private void UpdateSleeping(Entity e)
	{
	}

	private void ExitSleeping(Entity e)
	{
	}

	private void EnterExplore(Entity e)
	{
	}

	private void UpdateExplore(Entity e)
	{
	}

	private void ExitExplore(Entity e)
	{
	}

	private void EnterGoTown(Entity e)
	{
	}

	private void UpdateGoTown(Entity e)
	{
	}

	private void ExitGoTown(Entity e)
	{
	}

	private void EnterBattle(Entity e)
	{
	}

	private void UpdateBattle(Entity e)
	{
	}

	private void ExitBattle(Entity e)
	{
	}

	private void EnterDown(Entity e)
	{
	}

	private void UpdateDown(Entity e)
	{
	}

	private void ExitDown(Entity e)
	{
	}

	private void EnterConstruct(Entity e)
	{
	}

	private void UpdateConstruct(Entity e)
	{
	}

	private void ExitConstruct(Entity e)
	{
	}

	private void EnterRescue(Entity e)
	{
	}

	private void UpdateRescue(Entity e)
	{
	}

	private void ExitRescue(Entity e)
	{
	}

	private void AbortLookout(Entity e)
	{
	}

	private void EnterLookout(Entity e)
	{
	}

	private void UpdateLookout(Entity e)
	{
	}

	private void ExitLookout(Entity e)
	{
	}

	private void EnterTransport(Entity e)
	{
	}

	private void UpdateTransport(Entity e)
	{
	}

	private void ExitTransport(Entity e)
	{
	}

	private void EnterCraft(Entity e)
	{
	}

	private static void SuspendCraft(Entity e, string reason = null)
	{
	}

	private void UpdateCraft(Entity e)
	{
	}

	private void ExitCraft(Entity e)
	{
	}

	private void EnterSupplyMaterial(Entity e)
	{
	}

	private static void SuspendSupplyMaterial(Entity e, string reason = null)
	{
	}

	private void UpdateSupplyMaterial(Entity e)
	{
	}

	private void ExitSupplyMaterial(Entity e)
	{
	}

	private void EnterDestroying(Entity e)
	{
	}

	private void UpdateDestroying(Entity e)
	{
	}

	private void ExitDestroying(Entity e)
	{
	}

	private void EnterCaptureAnimal(Entity e)
	{
	}

	private void UpdateCaptureAnimal(Entity e)
	{
	}

	private void ExitCaptureAnimal(Entity e)
	{
	}

	private void EnterMining(Entity e)
	{
	}

	private void UpdateMining(Entity e)
	{
	}

	private void ExitMining(Entity e)
	{
	}

	private static Entity SearchAvailableFurnitureRandomly(Entity e)
	{
		return null;
	}

	private void EnterUseFurniture(Entity e)
	{
	}

	private void UpdateUseFurniture(Entity e)
	{
	}

	private void ExitUseFurniture(Entity e)
	{
	}

	private void EnterRecovery(Entity e)
	{
	}

	private void UpdateRecovery(Entity e)
	{
	}

	private void ExitRecovery(Entity e)
	{
	}

	private void EnterFarming(Entity e)
	{
	}

	private void UpdateFarming(Entity e)
	{
	}

	private void ExitFarming(Entity e)
	{
	}

	private Entity SearchTreasureAnalysisFacilityAtHomeOf(Entity e)
	{
		return null;
	}

	private void EnterTreasureAnalysing(Entity e)
	{
	}

	private void UpdateTreasureAnalysing(Entity e)
	{
	}

	public void TreasureBoxResult(Queue<TreasureData.TreasureResult> resultQueue, Entity treasure = null, bool addsPopup = false)
	{
	}

	private void ExitTreasureAnalysing(Entity e)
	{
	}

	private void EnterStandBehindRegi(Entity e)
	{
	}

	private void UpdateStandBehindRegi(Entity e)
	{
	}

	private void ExitStandBehindRegi(Entity e)
	{
	}

	private void EnterBilling(Entity e)
	{
	}

	private void UpdateBilling(Entity e)
	{
	}

	private void ExitBilling(Entity e)
	{
	}

	private void EnterBreeding(Entity e)
	{
	}

	private void UpdateBreeding(Entity e)
	{
	}

	private void ExitBreeding(Entity e)
	{
	}

	private void EnterResearching(Entity e)
	{
	}

	private void UpdateResearching(Entity e)
	{
	}

	private void ExitResearching(Entity e)
	{
	}

	private void EnterConquering(Entity e)
	{
	}

	private void UpdateConquering(Entity e)
	{
	}

	private void ExitConquering(Entity e)
	{
	}

	private void EnterWelcoming(Entity e)
	{
	}

	private void UpdateWelcoming(Entity e)
	{
	}

	private void ExitWelcoming(Entity e)
	{
	}

	private void EnterWastelandRestoring(Entity e)
	{
	}

	private void UpdateWastelandRestoring(Entity e)
	{
	}

	private void ExitWastelandRestoring(Entity e)
	{
	}

	private void EnterScouting(Entity e)
	{
	}

	private void UpdateScouting(Entity e)
	{
	}

	private void ExitScouting(Entity e)
	{
	}

	private void EnterRepairing(Entity e)
	{
	}

	private void UpdateRepairing(Entity e)
	{
	}

	private void ExitRepairing(Entity e)
	{
	}

	private static Entity SearchAvailableOutdoorFacilityRandomly(Entity e)
	{
		return null;
	}

	private void EnterUseOutdoorFacility(Entity e)
	{
	}

	private void UpdateUseOutdoorFacility(Entity e)
	{
	}

	private void ExitUseOutdoorFacility(Entity e)
	{
	}

	private static int EquipDataToEquipExpType(EquipData equip)
	{
		return 0;
	}

	private static Entity SearchRandomlyShopsWhereCanGetEquipExp(Entity e)
	{
		return null;
	}

	private void EnterShopping(Entity e)
	{
	}

	private void UpdateShopping(Entity e)
	{
	}

	private void ExitShopping(Entity e)
	{
	}

	private void EnterSurveying(Entity e)
	{
	}

	private void UpdateSurveying(Entity e)
	{
	}

	private void ExitSurveying(Entity e)
	{
	}

	private void EnterCollecting(Entity e)
	{
	}

	private void UpdateCollecting(Entity e)
	{
	}

	private void ExitCollecting(Entity e)
	{
	}

	private void EnterRaiding(Entity e)
	{
	}

	private void UpdateRaiding(Entity e)
	{
	}

	private void ExitRaiding(Entity e)
	{
	}

	private void EnterTalking(Entity e)
	{
	}

	private void UpdateTalking(Entity e)
	{
	}

	private void ExitTalking(Entity e)
	{
	}

	private void EnterDating(Entity e)
	{
	}

	private void UpdateDating(Entity e)
	{
	}

	private void ExitDating(Entity e)
	{
	}

	private static void ExitHumanState(World world, Entity e, int currentState, int nextState)
	{
	}

	public static void CancelMaterialGatherReserve(World world, Entity entity)
	{
	}

	private bool SearchAndDestroy(Entity e, int xi, int yi)
	{
		return false;
	}

	private bool AbortDestroyingIfNeed(Entity e)
	{
		return false;
	}

	private bool CanPickUpGatherable(Entity e, int fromXi, int fromYi, int radius)
	{
		return false;
	}

	private Entity SearchGatherable(int xi, int yi, int radius, Entity town)
	{
		return null;
	}

	public static int CalcSearchingRange(Entity e, SkillData skill = null)
	{
		return 0;
	}

	private static int CalcCraftTimeSecInOneDay(Entity e)
	{
		return 0;
	}

	private static bool CanCraft(ICraft craft, int dataType, Entity human, Entity studio, bool allowsUnfound)
	{
		return false;
	}

	private static bool IsCraftableDataType(int type)
	{
		return false;
	}

	private static int CalcCraftTimeFrame(Entity e, BaseData data)
	{
		return 0;
	}

	private static int CalcCraftTimeSec(Entity e, BaseData data)
	{
		return 0;
	}

	private static int CalcCollectingTimeFrame(Entity e, Entity spot)
	{
		return 0;
	}

	private static bool DecideToCollectSuccessfully(Entity e)
	{
		return false;
	}

	private bool AddCommnadsToMoveToRegi(Entity e)
	{
		return false;
	}

	private int DecideRecoveryParamId(Entity user, Entity facility)
	{
		return 0;
	}

	private int CalcRecoveryValue(Entity user, Entity facility, int paramId)
	{
		return 0;
	}

	private bool ReserveToRentVehicleAndSetAISubject(Entity e)
	{
		return false;
	}

	private Entity ReserveToRentVehicle(Entity e)
	{
		return null;
	}

	private bool SearchAndGather(Entity e)
	{
		return false;
	}

	private void SearchSpecialTreasure(Entity e)
	{
	}

	private void AttemptGathering(Entity e)
	{
	}

	private static Vector2D<int> SearchNearRaidLocation(Entity e, Rect[] rectsAroundTown)
	{
		return null;
	}

	private static Vector2D<int> SelectRaidLocation(Entity e)
	{
		return null;
	}

	private static Rect[] GetRectsAroundTown(Entity e)
	{
		return null;
	}

	private void UpdateVisitor(Entity e)
	{
	}

	private void EnterStateVisitor(Entity e)
	{
	}

	private void UpdateStateVisitor(Entity e)
	{
	}

	private void ExitStateVisitor(Entity e)
	{
	}

	private void EnterVisitorGoGate(Entity e)
	{
	}

	private void UpdateVisitorGoGate(Entity e)
	{
	}

	private void ExitVisitorGoGate(Entity e)
	{
	}

	private void EnterVisitorVisitTown(Entity e)
	{
	}

	private void UpdateVisitorVisitTown(Entity e)
	{
	}

	private void ExitVisitorVisitTown(Entity e)
	{
	}

	private void EnterVisitorReturnExit(Entity e)
	{
	}

	private void UpdateVisitorReturnExit(Entity e)
	{
	}

	private void ExitVisitorReturnExit(Entity e)
	{
	}

	private void EnterVisitorSleeping(Entity e)
	{
	}

	private void UpdateVisitorSleeping(Entity e)
	{
	}

	private void ExitVisitorSleeping(Entity e)
	{
	}

	private void EnterVisitorWandering(Entity e)
	{
	}

	private void UpdateVisitorWandering(Entity e)
	{
	}

	private void ExitVisitorWandering(Entity e)
	{
	}

	private void EnterVisitorGoHome(Entity e)
	{
	}

	private void UpdateVisitorGoHome(Entity e)
	{
	}

	private void EnterVisitorDown(Entity e)
	{
	}

	private void UpdateVisitorDown(Entity e)
	{
	}

	private void ExitVisitorDown(Entity e)
	{
	}

	private void ExitVisitorGoHome(Entity e)
	{
	}

	private void GoToOtherShop(Entity e, BalloonFlags balloonFlags = (BalloonFlags)0L)
	{
	}

	public static int GetExhibitSilverPrice(Entity shelf)
	{
		return 0;
	}

	public static int GetExhibitWatchCountLimit(Entity exhibit)
	{
		return 0;
	}

	public static Entity SearchExhibit(Entity shelf)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
