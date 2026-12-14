using System;
using model.resident;

namespace ecs;

public class DecouplingCoupleEventArgs : EventArgs
{
	public readonly Couple Couple;

	public DecouplingCoupleEventArgs(Couple couple)
	{
	}
}
