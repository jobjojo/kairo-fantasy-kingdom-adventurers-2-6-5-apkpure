namespace kairo.unity.ecs;

public interface IFilter
{
	bool Matches(Entity entity);
}
