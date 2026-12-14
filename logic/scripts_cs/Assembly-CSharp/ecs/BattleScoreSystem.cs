using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using model.battle;
using model.conquest;

namespace ecs;

public class BattleScoreSystem : BaseSystem, IInitSystem, ISystem
{
	public struct BattleScoreLog
	{
		public int entryDayNumber;

		public long point;

		public int rank;
	}

	private const int MAX_SCORE_LOG_NUM = 30;

	private static BattleScoreSystem instance_;

	private int frame_;

	[NotSerialized]
	public bool IsBattleScoreChecked;

	[NotSerialized]
	private long todayNumber_;

	[NotSerialized]
	private List<BattleScoreLog> battleScoreLogs_;

	public BattleScoreSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public void UpdateBattleScore(AttackResult<GameObject> result, bool allysAttack)
	{
	}

	public void UpdateBattleScore(AttackResult<Entity> result, bool allysAttack)
	{
	}

	private void UpdateBattleScore(int damage, int receiverHp, bool allysAttack)
	{
	}

	private int CalcBattlePoint(int damage, int receiverHp)
	{
		return 0;
	}

	private void AddBattleScore(int point)
	{
	}

	private void SubBattleScore(int point)
	{
	}

	public long GetBattleScore()
	{
		return 0L;
	}

	public void ResetBattleScore()
	{
	}

	public bool IsSentBattleScoreToday()
	{
		return false;
	}

	public List<BattleScoreLog> GetBattleScoreLog()
	{
		return null;
	}

	public void AddBattleScoreLog(int day, long point)
	{
	}

	public void UpdateBattleScoreRanking(int dayNumber, int rank)
	{
	}

	public static bool IsEnabledTime()
	{
		return false;
	}

	public void CheckRanking(bool force = false)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
