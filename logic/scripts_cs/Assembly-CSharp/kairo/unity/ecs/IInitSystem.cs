using kairo.unity.attribute;

namespace kairo.unity.ecs;

[NotSerialized]
public interface IInitSystem : ISystem
{
	void Init(World world);
}
