using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;
using model.battle;
using model.conquest;

namespace ecs;

[NotSerialized]
public class BattleSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem, IPausable
{
	private struct Command
	{
		public enum Type
		{
			Item = 1,
			GiveUp = 2
		}

		public Type type { get; private set; } = (Type)0;

		public string name { get; private set; } = null;

		public int dataId { get; private set; } = 0;

		public Command(Type type, string name, int dataId = -1)
		{
		}
	}

	private enum BattleResult
	{
		None = 0,
		Victory = 1,
		Defeat = 2,
		GiveUp = 3
	}

	public enum PrizeType
	{
		Treasure = 0,
		Exp = 1
	}

	public struct Prize
	{
		public PrizeType type { get; } = PrizeType.Treasure;

		public int dataId { get; } = 0;

		public int paramId { get; } = 0;

		public int value { get; } = 0;

		public Prize(PrizeType type, int dataId, int paramId, int value)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetAllMembers_003Ed__78 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Team[] teams;

		public Team[] _003C_003E3__teams;

		private Team[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private Entity[] _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		Entity IEnumerator<Entity>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllMembers_003Ed__78(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Entity> IEnumerable<Entity>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public const int STATE_STARTING = 0;

	public const int STATE_BONUS_CHANCE = 1;

	public const int STATE_BATTLING = 2;

	public const int STATE_ENDING = 3;

	public const int STATE_GETTING_EXP = 4;

	public const int BONUS_CHANCE_NONE = 0;

	public const int BONUS_CHANCE_EXP = 1;

	public const int BONUS_CHANCE_TREASURE = 2;

	private const int ENTER_PROC_MOVE_LENGTH = 250;

	private const int ENTER_PROC_MOVE_FRAME = 20;

	private const int BONUS_CHANCE_FRAME_LENGTH = 60;

	private readonly Dictionary<int, Action> enterStateTable_;

	private readonly Dictionary<int, Action> updateStateTable_;

	private readonly Dictionary<int, Action> exitStateTable_;

	private int state_;

	private int frame_;

	private Team[] teams_;

	private BossConquest conquest_;

	private BattleResult result_;

	private List<Prize> prizes_;

	private int retryCount_;

	public bool isPvP_;

	public bool isGuerrilla_;

	private int[] enterProcArray_;

	private SubForm dialog_;

	private List<Command> commandList_;

	private int bonusChance_;

	public int state => 0;

	public int bonusChance => 0;

	private Team OwnTeam => default;

	private Team OpponentTeam => default;

	public BattleSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public void Start(TeamMember ownMember, TeamMember opponentMember, BossConquest conquest = null, bool isPvP = false, bool isGuerrilla = false)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void ChangeState(int state)
	{
	}

	public void AddPrize(Prize prize)
	{
	}

	private void ClearPrizes()
	{
	}

	public void AddGuerrillaPrize()
	{
	}

	private void GiveUp()
	{
	}

	private bool PushRetryConfirmDialog()
	{
		return false;
	}

	private void EnterStateStarting()
	{
	}

	private void UpdateStateStarting()
	{
	}

	private void ExitStateStarting()
	{
	}

	private void EnterStateBonusChance()
	{
	}

	private void UpdateStateBonusChance()
	{
	}

	private void ExitStateBonusChance()
	{
	}

	private void EnterStateBattling()
	{
	}

	private void UpdateStateBattling()
	{
	}

	private void ExitStateBattling()
	{
	}

	private void EnterStateEnding()
	{
	}

	private void UpdateStateEnding()
	{
	}

	private void ExitStateEnding()
	{
	}

	private void EnterStateGettingExp()
	{
	}

	private void UpdateStateGettingExp()
	{
	}

	private void ExitStateGettingExp()
	{
	}

	public void Finish()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawOpponentTeamInfoBar(Graphics g, int x, int y)
	{
	}

	private void DrawOwnTeamInfoBar(Graphics g, int x, int y)
	{
	}

	private void DrawPrizeBar(Graphics g, int x, int y)
	{
	}

	private void DrawCommandButton(Graphics g, Command command, int x, int y, int index = -1)
	{
	}

	private void DrawCommandButtonList(Graphics g, int x, int y)
	{
	}

	private void OnAttack(AttackResult<Entity>[] results)
	{
	}

	private void OnCure(CureResult<Entity>[] results)
	{
	}

	private void OnTouchEvent(TouchEvent e)
	{
	}

	[IteratorStateMachine(typeof(_003CGetAllMembers_003Ed__78))]
	public static IEnumerable<Entity> GetAllMembers(Team[] teams)
	{
		return null;
	}

	private static bool IsAnnihilated(Team team)
	{
		return false;
	}

	private int FireMember(Entity e)
	{
		return 0;
	}

	private int FireTreasure(BossConquest conquest, int treasureDataId)
	{
		return 0;
	}

	public int GetTerrain()
	{
		return 0;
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
