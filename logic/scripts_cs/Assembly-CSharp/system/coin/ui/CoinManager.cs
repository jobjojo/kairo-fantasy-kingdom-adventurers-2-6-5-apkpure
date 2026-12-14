using System.Collections.Generic;
using kairo.unity.system.payment;
using kairo.unity.util;
using system.billing.ui;

namespace system.coin.ui;

public abstract class CoinManager
{
	protected static CoinManager instance_;

	protected List<CoinSet> conList_;

	public SecureInt COIN_INIT;

	public SecureInt COIN_MAX;

	public SecureInt EXPIRE_DAYS;

	public SecureInt LOG_MAX;

	private List<PaymentDataRecord> paymentBuffer_;

	private List<CoinLogRecord> log_;

	internal CoinManager()
	{
	}

	public static CoinManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void Load(byte[] data)
	{
	}

	public byte[] Write()
	{
		return null;
	}

	public void NewGame(bool take)
	{
	}

	public void LoadGame(byte[] data)
	{
	}

	public byte[] WriteGame()
	{
		return null;
	}

	public void AddCoin(int num, BillingItem item = null)
	{
	}

	public void AddCoin(int num, int logType, params int[] logParams)
	{
	}

	public void AddCoin(int num, BillingItem item, int logType, params int[] logParams)
	{
	}

	public void UseCoin(int num, int logType = 0, params int[] logParams)
	{
	}

	private void AddLog(int type, int before, int after, params int[] param)
	{
	}

	public int GetCoin()
	{
		return 0;
	}

	public int GetFreeCoin()
	{
		return 0;
	}

	public int GetPayCoin()
	{
		return 0;
	}

	public void UpdateExpiration()
	{
	}

	internal void SendPaymentRecord(bool async = true)
	{
	}

	public int GetCoinMax()
	{
		return 0;
	}

	public int GetExpireDays()
	{
		return 0;
	}

	public List<CoinSet> GetCoinList()
	{
		return null;
	}

	public List<CoinLogRecord> GetLog()
	{
		return null;
	}
}
