using java.io;
using kairo.unity.util;

namespace parameter;

public class Parameter : ISerializable
{
	private int id_;

	private int value_;

	private int maxValue_;

	private int extraValue_;

	private int extraMaxValue_;

	private int level_;

	private int maxLevel_;

	private int exp_;

	private int maxExp_;

	private int expBuf_;

	public int id => 0;

	public int value => 0;

	public int maxValue => 0;

	public int extraValue => 0;

	public int extraMaxValue => 0;

	public int level => 0;

	public int maxLevel => 0;

	public int exp
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int maxExp
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string name => null;

	public int rate => 0;

	public int levelRate => 0;

	public int expRate => 0;

	public int expBuf
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool hasMaxValue => false;

	public bool hasMaxLevel => false;

	public bool hasMaxExp => false;

	public Parameter(int id, int value, int maxValue, int level, int maxLevel, int exp, int maxExp)
	{
	}

	public Parameter()
	{
	}

	public int Add(int value)
	{
		return 0;
	}

	public int Add(int value, int maxValue)
	{
		return 0;
	}

	public void Set(int value, int maxValue, bool force = false)
	{
	}

	public void AddMaxValue(int value)
	{
	}

	public void SetMaxValue(int maxValue)
	{
	}

	public int Sub(int value)
	{
		return 0;
	}

	public int AddLevel(int level)
	{
		return 0;
	}

	public int SubLevel(int level)
	{
		return 0;
	}

	public void SetLevel(int level)
	{
	}

	public void AddMaxLevel(int value)
	{
	}

	public void SetMaxLevel(int maxValue)
	{
	}

	public void ChargeExpBuf(int exp)
	{
	}

	public void Full()
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
