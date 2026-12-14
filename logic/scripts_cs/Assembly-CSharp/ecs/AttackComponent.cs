using data;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class AttackComponent : IComponent
{
	public int skillDataId;

	public SkillData skill => null;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
