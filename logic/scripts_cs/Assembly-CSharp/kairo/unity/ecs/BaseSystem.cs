using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ui;
using main;
using surface;

namespace kairo.unity.ecs;

[NotSerialized]
public abstract class BaseSystem
{
	protected static readonly AppData apdat_;

	protected static readonly Canvas canvas_;

	protected static readonly FormManager formMan_;

	protected static readonly GameView view_;

	protected readonly World world_;

	private bool enabled_;

	public bool enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	static BaseSystem()
	{
	}

	protected BaseSystem(World world)
	{
	}

	public virtual void OnEnabled()
	{
	}

	public virtual void OnDisabled()
	{
	}

	public virtual void OnPause()
	{
	}

	public static string LT(string text, params object[] args)
	{
		return null;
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

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnDeserialized()
	{
	}
}
