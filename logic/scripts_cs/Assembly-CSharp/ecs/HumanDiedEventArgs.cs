using System;
using kairo.unity.ecs;

namespace ecs;

public class HumanDiedEventArgs : EventArgs
{
	public enum DiedReason
	{
		EndOfLife = 0,
		Inherited = 1,
		Relocated = 2,
		Dismiss = 3,
		FriendReturned = 4
	}

	public readonly Entity Human;

	public readonly DiedReason Reason;

	public HumanDiedEventArgs(Entity human, DiedReason reason)
	{
	}
}
