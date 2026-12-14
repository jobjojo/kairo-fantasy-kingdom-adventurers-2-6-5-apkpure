using System;
using model.resident;

namespace ecs;

public class MarriedEventArgs : EventArgs
{
	public readonly Couple Couple;

	public MarriedEventArgs(Couple couple)
	{
	}
}
