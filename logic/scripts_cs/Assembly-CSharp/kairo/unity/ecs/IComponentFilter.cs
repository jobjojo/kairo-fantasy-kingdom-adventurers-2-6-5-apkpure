namespace kairo.unity.ecs;

public interface IComponentFilter : IFilter
{
	IComponentFilter And(params int[] componentTypes);

	IComponentFilter Or(params int[] componentTypes);

	IComponentFilter Nor(params int[] componentTypes);
}
