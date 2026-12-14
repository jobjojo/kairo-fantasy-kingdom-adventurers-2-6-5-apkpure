using System;
using kairo.unity.ecs;

namespace ecs;

public class AddedExhibitUseCountEventArgs : EventArgs
{
	public readonly Entity Shelf;

	public readonly Entity Land;

	public AddedExhibitUseCountEventArgs(Entity shelf, Entity land)
	{
	}
}
