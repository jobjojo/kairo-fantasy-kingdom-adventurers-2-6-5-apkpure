using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class TerritorySystem : BaseSystem, IInitSystem, ISystem
{
	[Bytes(1, 4)]
	private int[] states_;

	public TerritorySystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool IsTerritory(int xi, int yi)
	{
		return false;
	}

	public bool IsOutOfTerritory(int xi, int yi)
	{
		return false;
	}

	public void SetTerritory(int xi, int yi, bool territorial)
	{
	}

	private int CalcKey(int xi, int yi)
	{
		return 0;
	}

	public override void OnEnabled()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
