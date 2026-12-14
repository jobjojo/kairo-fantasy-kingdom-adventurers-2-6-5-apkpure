using System;
using kairo.unity.ecs;

namespace ecs;

public class GetExpEventArgs : EventArgs
{
	public readonly Entity Entity;

	public readonly int ParamId;

	public readonly int AddExp;

	public GetExpEventArgs(Entity entity, int paramId, int addExp)
	{
	}
}
