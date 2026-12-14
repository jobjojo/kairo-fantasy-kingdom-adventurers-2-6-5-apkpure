namespace model.battle;

public struct Team
{
	public int Id { get; private set; } = 0;

	public TeamMember Member { get; private set; } = default;

	public Team(int id, TeamMember member)
	{
	}
}
