using System;
using kairo.unity.ecs;

namespace ecs;

public class TakeDamageEventArgs : EventArgs
{
	public readonly Entity Attacker;

	public readonly Entity Receiver;

	public readonly int Damage;

	public TakeDamageEventArgs(Entity attacker, Entity receiver, int damage)
	{
	}
}
