namespace ecs;

public struct BornMonsterCandidate
{
	public readonly int MonsterDataId = 0;

	public readonly BornPossibility Possibility = BornPossibility.Low;

	public int Rate => 0;

	public BornMonsterCandidate(int monsterDataId, BornPossibility possibility)
	{
	}
}
