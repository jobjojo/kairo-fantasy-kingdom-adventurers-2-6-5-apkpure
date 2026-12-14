using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.secure;

namespace ecs;

public class ItemSystem : BaseSystem, IInitSystem, ISystem
{
	[CompilerGenerated]
	private sealed class _003CPopAllItemFromWarehouse_003Ed__12 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Entity warehouse;

		public Entity _003C_003E3__warehouse;

		private ItemData itemData;

		public ItemData _003C_003E3__itemData;

		public ItemSystem _003C_003E4__this;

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
		public _003CPopAllItemFromWarehouse_003Ed__12(int _003C_003E1__state)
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

	[NotSerialized]
	private ItemData[] targetItemData_;

	[NotSerialized]
	private Dictionary<int, Dictionary<int, int>> townItemStockTable_;

	public ItemSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public int AddItem(Entity town, ItemData itemData, int num)
	{
		return 0;
	}

	private int AddItemToWarehouse(Entity town, ItemData itemData, int num)
	{
		return 0;
	}

	public bool SubItem(Entity town, ItemData itemData, int num)
	{
		return false;
	}

	private bool SubItemFromWarehouse(Entity town, ItemData itemData, int num)
	{
		return false;
	}

	private void PushItemToWarehouse(Entity warehouse, ItemData itemData)
	{
	}

	private void PopAndDestroyItemFromWarehouse(Entity warehouse, ItemData itemData, int num)
	{
	}

	public Entity PopItemFromWarehouse(Entity warehouse, Func<ItemData, bool> predicate, int num)
	{
		return null;
	}

	public Entity PopItemFromWarehouse(Entity warehouse, ItemData itemData, int num)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CPopAllItemFromWarehouse_003Ed__12))]
	public IEnumerable<Entity> PopAllItemFromWarehouse(Entity warehouse, ItemData itemData)
	{
		return null;
	}

	public static IEnumerable<ItemData> EnumerateItemData(Entity warehouse)
	{
		return null;
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnAddedItemToWarehouse(Entity warehouse, ItemData itemData)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnTownCreate(Entity town)
	{
	}

	private Dictionary<int, int> GetStockTable(Entity town)
	{
		return null;
	}

	public XInt GetItemStock(Entity town, ItemData itemData)
	{
		return default;
	}

	public bool CheckItem(Entity town, ItemData itemData, int num)
	{
		return false;
	}

	public bool HasItem(Entity town, ItemData itemData)
	{
		return false;
	}

	private void AddStockInTable(Entity town, ItemData itemData, int num)
	{
	}

	private void SubStockInTable(Entity town, ItemData itemData, int num)
	{
	}

	private Dictionary<int, int> CreateStockTable(Entity town)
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
