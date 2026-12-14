using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ecs;

namespace model.conquest;

public class BossConquest : Conquest
{
	public static class State
	{
		public const int Hidden = 0;

		public const int Found = 1;

		public const int WaitingForMember = 2;

		public const int Battling = 3;

		public const int Victory = 4;

		public const int Lose = 5;
	}

	public override int type => 0;

	public int areaDataId { get; set; }

	public long bossId { get; set; }

	public List<int> followerDataIds { get; set; }

	public AreaData data => null;

	public Entity boss => null;

	public override int xi => 0;

	public override int yi => 0;

	public int spBossDataId { get; set; }

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
