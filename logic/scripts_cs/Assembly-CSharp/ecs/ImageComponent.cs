using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ImageComponent : IComponent
{
	[Bytes(1, 1)]
	public int[] resIds;

	[Bytes(2, 1)]
	public int[] texIds;

	[Bytes(2, 1)]
	public int[] texUList;

	[Bytes(2, 1)]
	public int[] texVList;

	[Bytes(2, 1)]
	public int[] texWList;

	[Bytes(2, 1)]
	public int[] texHList;

	public int resId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int texId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int texU
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int texV
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int texW
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int texH
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
