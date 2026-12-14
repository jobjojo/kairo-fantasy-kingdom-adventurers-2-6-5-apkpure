using System.Collections.Generic;
using data;
using ext.util;
using java.io;
using kairo.unity.ecs;

namespace model.conquest;

public class DungeonConquest : Conquest
{
	public static class State
	{
		public const int None = 0;

		public const int WaitingForMember = 1;

		public const int Advancing = 2;

		public const int EnemyAppearing = 3;

		public const int Battling = 4;

		public const int MemberAttacking = 5;

		public const int EnemyAttacking = 6;

		public const int MemberKnockedOut = 7;

		public const int EnemyKnockedOut = 8;

		public const int FormationToFront = 9;

		public const int GettingTreasure = 10;

		public const int Lose = 11;

		public const int Victory = 12;

		public const int Completed = 13;

		public const int FadeShift = 14;

		public const int GettingExp = 15;
	}

	public override int type => 0;

	public int dataId { get; set; }

	public long dungeonId { get; set; }

	public int travelDistance { get; set; }

	public int travelDepth { get; set; }

	public Queue<GameObject> memberQueue { get; set; }

	public PriorityQueue<GameObject> dungeonObjectQueue { get; set; }

	public List<GameObject> effectList { get; set; }

	public Queue<int> gotTreasureDataIds { get; set; }

	public int gainExp { get; set; }

	public int gainExpParamId { get; set; }

	public DungeonData data => null;

	public Entity dungeon => null;

	public int progressRate => 0;

	public bool isEndlessDungeon => false;

	public override int xi => 0;

	public override int yi => 0;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
