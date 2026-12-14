using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using ext.util;
using game.friend;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class TownSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, ILateUpdateSystem, IDynamicDrawSystem, IDrawable
{
	[CompilerGenerated]
	private sealed class _003CEnumerateLocationsOutOfTownTerritory_003Ed__98 : IEnumerable<Location>, IEnumerable, IEnumerator<Location>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Location _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TownSystem _003C_003E4__this;

		private int _003Cw_003E5__2;

		private int _003Ch_003E5__3;

		private TerritorySystem _003CterritorySystem_003E5__4;

		private int _003Cyi_003E5__5;

		private int _003Cxi_003E5__6;

		Location IEnumerator<Location>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CEnumerateLocationsOutOfTownTerritory_003Ed__98(int _003C_003E1__state)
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
		IEnumerator<Location> IEnumerable<Location>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private const int RESIDENT_FULL_BUTTON_HIDE_FRAME = 60;

	private int createdTownsNum_;

	private Entity currentTown_;

	[NotSerialized]
	private Dictionary<int, List<Entity>> woundeds_;

	[NotSerialized]
	private Dictionary<int, List<Entity>> buildings_;

	[NotSerialized]
	public Dictionary<int, List<Entity>> constructingExpansionChipTable_;

	[NotSerialized]
	private int frame_;

	[NotSerialized]
	private int buttonHideFrame_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private Entity[] townsCache_;

	[NotSerialized]
	private int currentIndex_;

	[NotSerialized]
	private List<Entity> removalTowns_;

	public Entity currentTown => null;

	public Entity[] towns => null;

	public int townsCount => 0;

	public IEnumerable<Entity> residents => null;

	public int residentsCount => 0;

	public int woundedsCount => 0;

	public TownSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public bool NeedsLateUpdate()
	{
		return false;
	}

	public void LateUpdate()
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public Entity AddRandomFriendResident(int x, int z, Entity town)
	{
		return null;
	}

	public Entity AddFriendResident(GameFriend gameFri, int x, int z, Entity town)
	{
		return null;
	}

	private void DrawRankupButton(Graphics g)
	{
	}

	private void DrawRankupButton(Graphics g, Entity townEntity)
	{
	}

	private void DrawResidentAddButton(Graphics g)
	{
	}

	private void DrawResidentAddButton(Graphics g, Entity townEntity, int frame)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnTouchCamera(Vector2D<int> pos)
	{
	}

	private void OnCameraTouchDown(Vector2D<int> pos)
	{
	}

	private void OnCameraTouchClick(Vector2D<int> pos)
	{
	}

	private void OnCameraTouchDrag(Vector2D<int> pos)
	{
	}

	private void OnDropoff(Entity entity)
	{
	}

	private void OnTownCreate(Entity entity)
	{
	}

	private void OnTownhallTouch(Entity entity)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	private void OnTownAttack(Entity town)
	{
	}

	private void OnGetExp(GetExpEventArgs args)
	{
	}

	private void OnProjectileImpact(Entity e)
	{
	}

	private void OnAddTownArea(TownArea area)
	{
	}

	private void OnBelongToTown(BelongToTownEventArgs args)
	{
	}

	private void OnRemovedTown(RemovedTownEventArgs args)
	{
	}

	public static bool CanRankup(Entity townEntity)
	{
		return false;
	}

	public static bool Rankup(World world, Entity townEntity)
	{
		return false;
	}

	public static int[] CalcHighscoreValues(World world, Entity townEntity)
	{
		return null;
	}

	public Entity SearchTown(Entity townhall)
	{
		return null;
	}

	public Entity SearchTown(int townId)
	{
		return null;
	}

	public Entity SearchNearestTown(int xi, int yi, bool limitsOfDistance = true)
	{
		return null;
	}

	public int SelectNextTown()
	{
		return 0;
	}

	public int SelectPrevTown()
	{
		return 0;
	}

	public void SetCurrentTown(Entity town)
	{
	}

	public void SetCurrentTown(int index)
	{
	}

	public int GetCurrentTonwIndex()
	{
		return 0;
	}

	private void OnWound(Entity e)
	{
	}

	public List<Entity> GetWoundeds(int townId)
	{
		return null;
	}

	public bool ContainsWounded(Entity e)
	{
		return false;
	}

	public void AddWounded(Entity e)
	{
	}

	public void RemoveWounded(Entity e)
	{
	}

	private void VerifyAndFixWoundeds()
	{
	}

	public static bool IsResidentsEmpty(World world, Entity town)
	{
		return false;
	}

	public static bool IsResidentsFull(World world, Entity town)
	{
		return false;
	}

	public static int CountResidents(World world, Entity town)
	{
		return 0;
	}

	public static int GetMaxResidents(Entity town)
	{
		return 0;
	}

	public static IEnumerable<Entity> GetResidents(World world, Entity town, bool inFrined = false)
	{
		return null;
	}

	public static void AttachResident(World world, Entity townEntity, Entity residentEntity)
	{
	}

	public static void DetachResident(Entity resident)
	{
	}

	public static void FillWater(World world, int xi, int yi, int w, int h)
	{
	}

	private void AddBuilding(int townId, Entity buildingEntity)
	{
	}

	private bool RemoveBuilding(int townId, Entity building)
	{
		return false;
	}

	private void RemoveInvalidBuildings()
	{
	}

	public List<Entity> GetBuildings(int townId)
	{
		return null;
	}

	public List<Entity> SearchBuildingsCategoryOf(Entity townEntity, int category)
	{
		return null;
	}

	public int CountFacilities(Entity town, int mapChipDataId = -1)
	{
		return 0;
	}

	public static int GetTownAreaExpansionRadius(Entity chip)
	{
		return 0;
	}

	public static Rect GetTownAreaExpansionRect(Entity chip)
	{
		return null;
	}

	private void CreateConstructingExpansionChipTable()
	{
	}

	private List<Entity> GetConstructingExpansionChips(Entity town)
	{
		return null;
	}

	public bool IsConstructingExpansionChipArea(int xi, int yi)
	{
		return false;
	}

	private void EntityAdded(Entity entity, int componentType, IComponent component)
	{
	}

	private void EntityRemoved(Entity entity, int componentType, IComponent component)
	{
	}

	public static bool IsTownTerritory(Entity town, int xi, int yi)
	{
		return false;
	}

	public bool IsTownTerritory(int xi, int yi)
	{
		return false;
	}

	public bool IsOutOfTownTerritory(int xi, int yi)
	{
		return false;
	}

	public IEnumerable<Location> EnumerateLocationsOfTownTerritory()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateLocationsOutOfTownTerritory_003Ed__98))]
	public IEnumerable<Location> EnumerateLocationsOutOfTownTerritory()
	{
		return null;
	}

	public IEnumerable<Rect> EnumerateAllTownsArea()
	{
		return null;
	}

	public IEnumerable<Rect> EnumerateTownArea(Entity town)
	{
		return null;
	}

	public bool ContainsExpansionChip(Entity town, int xi, int yi, bool containsConstruction)
	{
		return false;
	}

	public bool ContainsExpansionChip(int xi, int yi, bool containsConstruction)
	{
		return false;
	}

	public Entity SearchTown(int xi, int yi)
	{
		return null;
	}

	public IEnumerable<Entity> SearchTowns(int xi, int yi)
	{
		return null;
	}

	public static int CountWorkers(World world, Entity town, JobData job)
	{
		return 0;
	}

	public static Entity SearchStaff(World world, Entity chipEntity)
	{
		return null;
	}

	public static void AttachStaff(Entity facilityEntity, Entity humanEntity, int index = 0)
	{
	}

	public static void DetachStaff(Entity facilityEntity, int index = 0)
	{
	}

	public static void DetachStaff(Entity facilityEntity, Entity humanEntity)
	{
	}

	public static void DetachAllStaffs(Entity facility)
	{
	}

	public static int GetStaffIndex(Entity facilityEntity, Entity humanEntity)
	{
		return 0;
	}

	public static Entity SearchEmptyPasture(Entity townEntity)
	{
		return null;
	}

	public bool UsePoint(int type, int use)
	{
		return false;
	}

	public static int GetMaxTownRank()
	{
		return 0;
	}

	public Entity SelectCurrentTown(Vector2D<int> cursorPos)
	{
		return null;
	}

	private void UpdateTownsCache()
	{
	}

	public static bool IsMaxTownRank(Entity town)
	{
		return false;
	}

	public static void AddWarehouseToKingdomOrTownParam(Entity warehouse, Entity town)
	{
	}

	public static bool AddWarehouseToKingdomParam(Entity warehouse)
	{
		return false;
	}

	public static bool AddWarehouseToTownParam(Entity warehouse, Entity town)
	{
		return false;
	}

	public bool AnyTownCanRankup()
	{
		return false;
	}

	public void FixCreatedTownsNum()
	{
	}

	public void FixDictionariesTownIdKey(List<(int oldTownId, int newTownId)> fixedTownIds)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
