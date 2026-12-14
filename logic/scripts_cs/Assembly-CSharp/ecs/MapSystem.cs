using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.map;
using kairo.unity.math;

namespace ecs;

public class MapSystem : BaseSystem, IInitSystem, ISystem
{
	[Flags]
	public enum MapChipCreationFlags
	{
		Default = 0,
		AreaToPlayable = 1
	}

	[CompilerGenerated]
	private sealed class _003CGetMapChipsOfCategoriesInRect_003Ed__30 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int xi;

		public int _003C_003E3__xi;

		private int yi;

		public int _003C_003E3__yi;

		private World world;

		public World _003C_003E3__world;

		private bool includesConstruction;

		public bool _003C_003E3__includesConstruction;

		private IEnumerable<int> categories;

		public IEnumerable<int> _003C_003E3__categories;

		private IEnumerable<Entity> excludeLocations;

		public IEnumerable<Entity> _003C_003E3__excludeLocations;

		private IEnumerable<Entity> excludeLands;

		public IEnumerable<Entity> _003C_003E3__excludeLands;

		private int width;

		public int _003C_003E3__width;

		private int height;

		public int _003C_003E3__height;

		private int _003Cdy_003E5__2;

		private int _003Cdx_003E5__3;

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
		public _003CGetMapChipsOfCategoriesInRect_003Ed__30(int _003C_003E1__state)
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

	private const int TYPE_WATER = 0;

	private const int TYPE_GROUND = 1;

	private static readonly int[] SIDE_IMGS;

	private static readonly int[] WATER_EDGE_SIDE_LAYERS;

	private static readonly int[] WATER_EDGE_CORNER_LAYERS;

	private static readonly int[][] DIRECTIONS;

	[NotSerialized]
	private Map mapData_;

	[NotSerialized]
	private MapComponent map_;

	private int width => 0;

	private int height => 0;

	public MapSystem(World world)
		: base(null)
	{
	}

	public static bool ChangeMapChip(MapComponent map, int xi, int yi, int dataId, bool destroyChildren = true)
	{
		return false;
	}

	public static void DestroyChildren(World world, int xi, int yi)
	{
	}

	public static void DestroyChildren(World world, MapComponent map, int xi, int yi)
	{
	}

	public static void DestroyChildren(Entity parent)
	{
	}

	public static Entity GetMapChip(World world, Vector2D<int> loc, bool building = true)
	{
		return null;
	}

	public static Entity GetMapChip(World world, Location loc, bool building = true)
	{
		return null;
	}

	public static Entity GetMapChip(World world, int xi, int yi, bool building = true)
	{
		return null;
	}

	public static Entity GetMapChip(MapComponent map, int xi, int yi, bool building = true)
	{
		return null;
	}

	public static Entity GetMapChipBuild(World world, int xi, int yi)
	{
		return null;
	}

	public static Entity GetMapChipBuild(World world, Vector2D<int> loc)
	{
		return null;
	}

	public static Entity GetMapChipBuild(MapComponent map, int xi, int yi)
	{
		return null;
	}

	public static Vector2D<int> GetRandomLocation(MapComponent map, int xi, int yi, int radius)
	{
		return null;
	}

	public static Vector2D<int> GetRandomLocation(MapComponent map, int xi, int yi, int width, int height)
	{
		return null;
	}

	public static Entity SearchMapChip(World world, int xi, int yi, int width, int height, int type, int category)
	{
		return null;
	}

	public static Entity GetMapChipOfCategoriesInRadiusRandomly(World world, int xi, int yi, int radius, IEnumerable<int> categories, IEnumerable<Entity> excludeLocations = null, IEnumerable<Entity> excludeLands = null, bool includesConstruction = false)
	{
		return null;
	}

	public static IEnumerable<Entity> GetMapChipsOfCategoriesInRadius(World world, int xi, int yi, int radius, IEnumerable<int> categories, IEnumerable<Entity> excludeLocations = null, IEnumerable<Entity> excludeLands = null, bool includesConstruction = false)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetMapChipsOfCategoriesInRect_003Ed__30))]
	public static IEnumerable<Entity> GetMapChipsOfCategoriesInRect(World world, int xi, int yi, int width, int height, IEnumerable<int> categories, IEnumerable<Entity> excludeLocations = null, IEnumerable<Entity> excludeLands = null, bool includesConstruction = false)
	{
		return null;
	}

	public static void SetMapChip(MapComponent map, int xi, int yi, Entity mapChip)
	{
	}

	public static Entity GetNeighborMapChip(MapComponent map, int xi, int yi, int dir)
	{
		return null;
	}

	public static bool CheckLocationInRange(MapComponent map, int xi, int yi, int width = 1, int height = 1)
	{
		return false;
	}

	public static int GetHeight(Entity mapChip)
	{
		return 0;
	}

	public static ModifyState GetModifyState(World world, int xi, int yi)
	{
		return ModifyState.None;
	}

	public void SetModifyState(int xi, int yi, ModifyState state)
	{
	}

	public void Init(World world)
	{
	}

	public void CreateMapChips(World world, int xi, int yi, int width, int height, MapChipCreationFlags flag = MapChipCreationFlags.Default)
	{
	}

	private void AddWaterEdge(Entity parent)
	{
	}

	private bool AddWaterEdgeSide(Entity parent, int index)
	{
		return false;
	}

	private bool AddWaterEdgeCorner(Entity parent, int index)
	{
		return false;
	}

	private void RemoveWaterEdge(Entity parent)
	{
	}

	public KeyValuePair<int, int> GetDefaultMapChipData(int xi, int yi)
	{
		return default;
	}

	private void PlacePort(World world, int xi, int yi)
	{
	}

	public void OutputAndOpenMapModifiedMarks(string fileName)
	{
	}

	private int GetWaterEdgeIndex(int xi, int yi)
	{
		return 0;
	}

	public static int GetEntranceDir(Entity e)
	{
		return 0;
	}

	private static int GetEntranceDir(int seblayer)
	{
		return 0;
	}

	public static int GetDirSebLayer(int dir)
	{
		return 0;
	}

	public void SaveMapData()
	{
	}

	private void LoadMapData()
	{
	}

	private static string GetMapDataFileName()
	{
		return null;
	}

	private static byte[] WriteMapData(Map map)
	{
		return null;
	}

	private static Map ReadMapData(byte[] data)
	{
		return null;
	}

	public override void OnEnabled()
	{
	}

	private void OnPlaceMapChip(Entity e)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnChangeMapChip(object[] objs)
	{
	}

	private void OnChangeMapChips(object[] objs)
	{
	}

	private void OnChangeMapChip(Entity e)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnDestructedMapChips(IEnumerable<Vector2D<int>> range)
	{
	}

	private void OnGrowNature(Entity e)
	{
	}

	private void OnOpenArea(List<Entity> entities)
	{
	}

	private void UpdateMapChipModifyState(Entity e)
	{
	}

	public bool RestoreWastelandToInitTerrain(Entity wasteland)
	{
		return false;
	}

	private void UpdateAroundWaterDarkness(Entity e)
	{
	}

	private void UpdateAroundWaterEdge(Entity e)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
