namespace kairo.unity.ecs;

public class Filter : IComponentFilter, IFilter
{
	private int[] andComponentTypes_;

	private int[] orComponentTypes_;

	private int[] norComponentTypes_;

	private int hashCode_;

	public static IComponentFilter And(params int[] componentTypes)
	{
		return null;
	}

	public static IComponentFilter Or(params int[] componentTypes)
	{
		return null;
	}

	public static IComponentFilter Nor(params int[] componentTypes)
	{
		return null;
	}

	IComponentFilter IComponentFilter.And(params int[] componentTypes)
	{
		return null;
	}

	IComponentFilter IComponentFilter.Or(params int[] componentTypes)
	{
		return null;
	}

	IComponentFilter IComponentFilter.Nor(params int[] componentTypes)
	{
		return null;
	}

	public bool Matches(Entity entity)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private int GetComponentTypesArrayHashCode(int[] componentTypes)
	{
		return 0;
	}

	public string ToString(string[] componentNames)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
