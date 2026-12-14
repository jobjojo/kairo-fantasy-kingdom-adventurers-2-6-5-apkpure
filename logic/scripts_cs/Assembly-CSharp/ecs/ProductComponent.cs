using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ProductComponent : IComponent
{
	[Bytes(1, 4)]
	public int dataType;

	[Bytes(2, 4)]
	public int dataId;

	public string name => null;

	public BaseData data => null;

	public EquipData equipData => null;

	public ItemData itemData => null;

	public int GetPrice(SellTarget target)
	{
		return 0;
	}

	public T GetData<T>() where T : BaseData
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
