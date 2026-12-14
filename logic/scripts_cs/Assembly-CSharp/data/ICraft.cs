namespace data;

public interface ICraft
{
	int CraftTimeSec { get; }

	int CraftTermStudioLevel { get; }

	int CraftTermIntelligence { get; }

	bool IsCraftable { get; }

	bool IsCrafted { get; }

	void AddCraftCount(int value);
}
