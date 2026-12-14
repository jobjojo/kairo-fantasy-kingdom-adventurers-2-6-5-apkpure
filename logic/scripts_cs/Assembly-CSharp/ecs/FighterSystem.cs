using System;
using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.type;
using kairo.unity.ui;
using model.battle;

namespace ecs;

[NotSerialized]
public class FighterSystem : BaseSystem, IInitSystem, ISystem, IDynamicDrawSystem, IDrawable, IUpdateSystem
{
	public static class State
	{
		public const int None = 0;

		public const int Waiting = 1;

		public const int Moving = 2;

		public const int Charging = 3;

		public const int Attacking = 4;

		public const int UsingSkill = 5;

		public const int Damaging = 6;

		public const int KnockingDown = 7;

		public const int Leaving = 8;

		public static readonly string[] NAMES;

		public static string ToString(int state)
		{
			return null;
		}
	}

	private class MemberOrder
	{
		public int Priority;

		public Entity Member;
	}

	public const int COLUMN_NUM = 5;

	private const int LEAVING_TIMEOUT_SEC = 5;

	private const float MOVE_SPEED = 4.46f;

	public const int ORDER_PRIORITY_TYPE_MOST_FRONT = 0;

	public const int ORDER_PRIORITY_TYPE_FRONT = 1;

	public const int ORDER_PRIORITY_TYPE_NORMAL = 2;

	public const int ORDER_PRIORITY_TYPE_ADVENTURER = 3;

	public const int ORDER_PRIORITY_TYPE_BACK = 4;

	public const int ORDER_PRIORITY_TYPE_LEADER = 5;

	private static readonly int[] ORDER_PRIORITIES;

	private readonly Dictionary<int, Action<Entity>> enterStateTable_;

	private readonly Dictionary<int, Action<Entity>> updateStateTable_;

	private readonly Dictionary<int, Action<Entity>> exitStateTable_;

	private Team[] teams_;

	private int loopCounter_;

	private int goodMatchAttributeFrame_;

	private int showingOpponentRankFrame_;

	public static int SE_PLAYING_RATE;

	private Team OwnTeam => default;

	private Team RivalTeam => default;

	public FighterSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void InitFighters(Team[] teams)
	{
	}

	private void InitFighters(Team team)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void ChangeState(int state, Entity e)
	{
	}

	private void EnterNone(Entity e)
	{
	}

	private void UpdateNone(Entity e)
	{
	}

	private void ExitNone(Entity e)
	{
	}

	private void EnterWaiting(Entity e)
	{
	}

	private void UpdateWaiting(Entity e)
	{
	}

	private void ExitWaiting(Entity e)
	{
	}

	private void EnterMoving(Entity e)
	{
	}

	private void UpdateMoving(Entity e)
	{
	}

	private void ExitMoving(Entity e)
	{
	}

	private void EnterCharging(Entity e)
	{
	}

	private void UpdateCharging(Entity e)
	{
	}

	private void ExitCharging(Entity e)
	{
	}

	private void EnterAttacking(Entity e)
	{
	}

	private void UpdateAttacking(Entity e)
	{
	}

	private void ExitAttacking(Entity e)
	{
	}

	private void EnterUsingSkill(Entity e)
	{
	}

	private void UpdateUsingSkill(Entity e)
	{
	}

	private void ExitUsingSkill(Entity e)
	{
	}

	private void EnterDamaging(Entity e)
	{
	}

	private void UpdateDamaging(Entity e)
	{
	}

	private void ExitDamaging(Entity e)
	{
	}

	private void EnterKnockingDown(Entity e)
	{
	}

	private void UpdateKnockingDown(Entity e)
	{
	}

	private void ExitKnockingDown(Entity e)
	{
	}

	private void EnterLeaving(Entity e)
	{
	}

	private void UpdateLeaving(Entity e)
	{
	}

	private void ExitLeaving(Entity e)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static void DrawGauges(Graphics g, int x, int y, Entity e)
	{
	}

	public void OnStart(Team[] teams)
	{
	}

	public void OnEnd()
	{
	}

	public void OnRetry()
	{
	}

	private void OnProjectileImpact(Entity e)
	{
	}

	private void OnAttack(AttackResult<Entity>[] results)
	{
	}

	private void OnCure(CureResult<Entity>[] results)
	{
	}

	public int GetRowOffset()
	{
		return 0;
	}

	private static int GetRowOffset(int opponentNum)
	{
		return 0;
	}

	private static int CalcGrid(int index, TeamMember member)
	{
		return 0;
	}

	private static int CalcGridColumn(int grid)
	{
		return 0;
	}

	private static int CalcGridRow(int grid)
	{
		return 0;
	}

	private static Point CalcGridCell(int dir, int rowOffset, int grid)
	{
		return default;
	}

	private static int CellToGrid(int dir, int rowOffset, int xi, int yi)
	{
		return 0;
	}

	private static int GridToCellXi(int grid)
	{
		return 0;
	}

	private static int GridToCellYi(int dir, int rowOffset, int grid)
	{
		return 0;
	}

	private static int CellXiToPositionX(World world, int xi)
	{
		return 0;
	}

	private static int CellYiToPositionZ(World world, int yi)
	{
		return 0;
	}

	private static int GridToPositionX(World world, int grid)
	{
		return 0;
	}

	private static int GridToPositionZ(World world, int dir, int rowOffset, int grid)
	{
		return 0;
	}

	private static int GetLastRow(int column, int teamId, Entity[] entities)
	{
		return 0;
	}

	private static int GetAligningDirection(int teamId)
	{
		return 0;
	}

	private static int GetOpponentTeamId(int teamId)
	{
		return 0;
	}

	private Team GetOpponentTeam(Entity e)
	{
		return default;
	}

	private static bool IsMostFront(int grid)
	{
		return false;
	}

	public static bool IsMostFront(Entity e)
	{
		return false;
	}

	private static bool IsAttackableTarget(Entity e)
	{
		return false;
	}

	public static Entity GetNearestOpponentInRange(Func<Entity, bool> test, Team opponentTeam, Entity e)
	{
		return null;
	}

	private static Entity GetFrontOpponent(Team opponentTeam, Entity e)
	{
		return null;
	}

	private static Entity GetNearestOpponentInRange(Team opponentTeam, Entity e)
	{
		return null;
	}

	private static bool CanUseSkill(Entity e)
	{
		return false;
	}

	private static bool CanAttackLongRangeNormally(Entity e)
	{
		return false;
	}

	private int DecideNextState(Entity e)
	{
		return 0;
	}

	private bool IsEmptyCell(int xi, int yi)
	{
		return false;
	}

	private bool IsFrontEmpty(Entity e)
	{
		return false;
	}

	private bool IsAdvanceable(Entity e)
	{
		return false;
	}

	private bool IsSomeoneOnSameGrid(Entity e)
	{
		return false;
	}

	private PointF? GetQueueingPosition(Entity e)
	{
		return null;
	}

	private Queue<Vector2D<int>> GetPath(PointF start, PointF end)
	{
		return null;
	}

	public bool ExistsOpponentIsInRange(Entity e, IEnumerable<kairo.unity.math.Location> range)
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
