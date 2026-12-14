using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

public class WarehouseSystem : BaseSystem, IInitSystem, ISystem, IDynamicDrawSystem, IDrawable
{
	private class WarehouseTable : Dictionary<int, HashSet<Entity>>
	{
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateWarehouses_003Ed__52 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public WarehouseSystem _003C_003E4__this;

		private Dictionary<int, WarehouseTable>.ValueCollection.Enumerator _003C_003E7__wrap1;

		private Dictionary<int, HashSet<Entity>>.ValueCollection.Enumerator _003C_003E7__wrap2;

		private HashSet<Entity>.Enumerator _003C_003E7__wrap3;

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
		public _003CEnumerateWarehouses_003Ed__52(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		private void _003C_003Em__Finally3()
		{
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

	private static readonly int[] WAREHOUSE_PARAM_IDS;

	[NotSerialized]
	private Dictionary<int, WarehouseTable> townWarehouseTable_;

	[NotSerialized]
	private ItemSystem itemSystem_;

	public WarehouseSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public static int AddMaterialToWarehouse(World world, Entity warehouse, int paramId, int num)
	{
		return 0;
	}

	public static int DropMaterialToWarehouse(World world, Entity warehouse, int paramId, Entity gatherable)
	{
		return 0;
	}

	public static bool PushGatherableToWarehouse(World world, Entity warehouse, Entity gatherable)
	{
		return false;
	}

	private static void AdjustGatherablePosition(Entity warehouse, Entity gatherable, int index)
	{
	}

	private static void AdjustGatherablesPosition(Entity warehouse, Func<Entity, bool> predicate)
	{
	}

	public static Entity PickupMaterialFromWarehouse(World world, Entity warehouse, int paramId, int num)
	{
		return null;
	}

	public static Entity PopItemFromWarehouse(Entity warehouse, int num, Func<ItemData, bool> predicate)
	{
		return null;
	}

	public static Entity PopItemFromWarehouse(Entity warehouse, ItemData itemData, int num)
	{
		return null;
	}

	private static Entity PopTreasureFromWarehouse(Entity warehouse)
	{
		return null;
	}

	private static Entity PopEggFromWarehouse(Entity warehouse)
	{
		return null;
	}

	public static Entity PopEggFromWarehouse(Entity warehouse, Entity egg)
	{
		return null;
	}

	private static Entity PopGatherableFromWarehouse(Entity warehouse, Func<Entity, bool> predicate, Action<Entity> popped = null)
	{
		return null;
	}

	private static Entity PopGatherableFromWarehouse(Entity warehouse, int num, Func<Entity, bool> predicate, Action<Entity> popped = null)
	{
		return null;
	}

	public static void UpdateWarehouseMaterialSebLayer(World world, Entity warehouse)
	{
	}

	private void AddTownToWarehouseTable(Entity town)
	{
	}

	private void RemoveTownFromWarehouseTable(Entity town)
	{
	}

	private void AddWarehouseToSet(Entity warehouse)
	{
	}

	private void RemoveWarehouseFromSet(Entity warehouse)
	{
	}

	public void AddInvisibleToAllItems()
	{
	}

	public void RemoveInvisibleFromAllItems()
	{
	}

	private void PopAndDropGatherableFromWarehouse(Entity warehouse)
	{
	}

	public IEnumerable<Entity> SearchEmptyWarehouses(Entity town, int paramId)
	{
		return null;
	}

	public Vector2D<int> SearchEmptyWarehousePosition(Entity town, int paramId)
	{
		return null;
	}

	public IEnumerable<Entity> SearchWarehousesHasStock(Entity town, int paramId)
	{
		return null;
	}

	public Entity ChooseRandomlyWarehouseHasStock(Entity town, int paramId)
	{
		return null;
	}

	public Vector2D<int> ChooseRandomlyWarehousePositionHasStock(Entity town, int paramId)
	{
		return null;
	}

	public IEnumerable<Entity> SearchInStockItemWarehouses(Entity town, Func<ItemData, bool> predicate)
	{
		return null;
	}

	public IEnumerable<Entity> SearchInStockItemWarehouses(Entity town, ItemData item)
	{
		return null;
	}

	public bool IsItemWarehousesFull(Entity town)
	{
		return false;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnTownCreate(Entity town)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnBelongToTown(BelongToTownEventArgs args)
	{
	}

	private void OnRemoveTown(RemovingTownEventArgs args)
	{
	}

	public static bool IsWarehouse(Entity e)
	{
		return false;
	}

	public static int CountItemInWarehouse(Entity e, ItemData item)
	{
		return 0;
	}

	public int TotalCapacityOfWarehouse(Entity town, int paramId)
	{
		return 0;
	}

	public int TotalStockInWarehouse(Entity town, int paramId)
	{
		return 0;
	}

	private WarehouseTable CreateWarehouseTable(Entity town)
	{
		return null;
	}

	private HashSet<Entity> CreateWarehouseSet(Entity town, int paramId)
	{
		return null;
	}

	public IEnumerable<Entity> GetAllWarehouses()
	{
		return null;
	}

	private WarehouseTable GetWarehouseTable(Entity town)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateWarehouses_003Ed__52))]
	public IEnumerable<Entity> EnumerateWarehouses()
	{
		return null;
	}

	public static WarehouseData GetWarehouseData(Entity warehouse)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
