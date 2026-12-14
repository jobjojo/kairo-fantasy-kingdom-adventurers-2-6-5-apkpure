using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class FencePlaceSystem : BaseSystem, IInitSystem, ISystem
{
	[CompilerGenerated]
	private sealed class _003CPlaceFences_003Ed__11 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int directions;

		public int _003C_003E3__directions;

		public FencePlaceSystem _003C_003E4__this;

		private Entity e;

		public Entity _003C_003E3__e;

		private int imgId;

		public int _003C_003E3__imgId;

		private bool adjustDepth;

		public bool _003C_003E3__adjustDepth;

		private int[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		Entity IEnumerator<Entity>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CPlaceFences_003Ed__11(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Entity> IEnumerable<Entity>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private const int FENCE_END = 4;

	[NotSerialized]
	private MapComponent map_;

	public FencePlaceSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public void PlaceLandFence(Entity entity)
	{
	}

	private void PlaceTownhallFence(Entity entity)
	{
	}

	private int GetFenceImgId(LandComponent land)
	{
		return 0;
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnPlaceMapChip(Entity e)
	{
	}

	private void AddModifyAnimations(IEnumerable<Entity> fences)
	{
	}

	private void AddModifyAnimation(Entity fence, int frame = 0)
	{
	}

	[IteratorStateMachine(typeof(_003CPlaceFences_003Ed__11))]
	private IEnumerable<Entity> PlaceFences(Entity e, int directions, int imgId, bool adjustDepth = true)
	{
		return null;
	}

	private Entity PlaceFence(Entity e, int dir, int imgId, bool adjustDepth = true)
	{
		return null;
	}

	private Entity PlaceBarrier(Entity e, int frame, int imgId)
	{
		return null;
	}

	private void ChangeFenceDir(Entity mapChip, int dir)
	{
	}

	private Entity ChangeBarrierFrame(Entity mapChip, int frame)
	{
		return null;
	}

	public override void OnEnabled()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
