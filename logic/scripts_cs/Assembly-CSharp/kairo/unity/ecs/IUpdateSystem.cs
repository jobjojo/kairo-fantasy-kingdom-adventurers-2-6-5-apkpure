using kairo.unity.attribute;

namespace kairo.unity.ecs;

[NotSerialized]
public interface IUpdateSystem : ISystem
{
	bool NeedsUpdate(int frameCount);

	void Update(int frameCount);
}
