using System;
using ext.util;
using java.io;
using kairo.unity.util;
using main;

namespace data;

public abstract class BaseData : ISerializable
{
	public const int STATE_UNFOUND = 0;

	public const int STATE_FOUND = 1;

	public int state_;

	public bool new_;

	public bool share_;

	public bool deleteNew_;

	protected static AppData apdat_;

	[NonSerialized]
	public int id_;

	[NonSerialized]
	public int flag_;

	public bool isUnfound => false;

	public bool isFound => false;

	public bool isNew => false;

	public int id
	{
		get
		{
			return 0;
		}
		protected set
		{
		}
	}

	public int flag
	{
		get
		{
			return 0;
		}
		protected set
		{
		}
	}

	private void OnCreate()
	{
	}

	public virtual void Load(StringArrayStream sas)
	{
	}

	public virtual void Share()
	{
	}

	public virtual void Find(bool isNew = true)
	{
	}

	public virtual void ChangeState(int state)
	{
	}

	public virtual void Deserialized()
	{
	}

	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public virtual void SerializeExtra(OutputStream stream)
	{
	}

	public virtual void DeserializeExtra(InputStream stream)
	{
	}

	public virtual void SerializeShare(OutputStream stream)
	{
	}

	public virtual void DeserializeShare(InputStream stream)
	{
	}

	public BaseData()
	{
	}

	public virtual BaseData Load(string data)
	{
		return null;
	}

	public virtual void NewGame()
	{
	}

	public bool Check(int bit)
	{
		return false;
	}
}
