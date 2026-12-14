using kairo.unity.util;

namespace model.conquest;

public interface IComponent : ISerializable
{
	ComponentType type { get; }
}
