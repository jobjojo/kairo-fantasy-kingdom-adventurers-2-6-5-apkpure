namespace data;

public interface ICopperCoinExchange
{
	bool canExchange { get; }

	int copperCoinExchangeRateNum { get; }
}
