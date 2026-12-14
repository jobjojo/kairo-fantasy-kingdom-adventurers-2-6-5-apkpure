using kairo.unity.attribute;

namespace kairo.unity.ecs;

[NotSerialized]
public interface ILateUpdateSystem : ISystem
{
	bool NeedsLateUpdate();

	void LateUpdate();
}
