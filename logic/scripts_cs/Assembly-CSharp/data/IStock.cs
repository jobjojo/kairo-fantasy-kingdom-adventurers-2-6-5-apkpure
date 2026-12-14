namespace data;

public interface IStock
{
	int stock { get; }

	int maxStock { get; }

	void AddStock(int value);

	void SubStock(int value);
}
