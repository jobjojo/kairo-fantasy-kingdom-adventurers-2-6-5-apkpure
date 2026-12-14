using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using ext.util;
using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;
using parameter;

namespace ecs;

[NotSerialized]
public class LandSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	[CompilerGenerated]
	private sealed class _003CGetLandsInView_003Ed__27 : IEnumerable<Entity>, IEnumerable, IEnumerator<Entity>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Entity _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private World world;

		public World _003C_003E3__world;

		private HashSet<Entity>.Enumerator _003C_003E7__wrap1;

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
		public _003CGetLandsInView_003Ed__27(int _003C_003E1__state)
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

	private const int BUTTON_HIDE_FRAME = 100;

	private Subset subset_;

	private MapComponent map_;

	private Entity currentLand_;

	private Entity lastSelectLand_;

	private Entity infoButton_;

	private SubForm dialog_;

	public int landsCount => 0;

	public LandSystem(World world)
		: base(null)
	{
	}

	public void Init(World world)
	{
	}

	private void OnCameraTouch(Vector2D<int> pos)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnChangeMapChip(object[] objs)
	{
	}

	private void OnPlaceLandChip(Entity entity)
	{
	}

	private void OnPlaceEntranceChip(Entity entity)
	{
	}

	private void OnButtonTouch(TouchEvent e, Entity entity)
	{
	}

	public static bool IsLandCompletelyWithinTownArea(Entity land, Entity town)
	{
		return false;
	}

	public static void ChangeToEntranceBuildState(Entity land)
	{
	}

	private void OnHumanDied(HumanDiedEventArgs args)
	{
	}

	private void OnChangeMonth(int oldMonth, int newMonth)
	{
	}

	public static void SetHouseId(Entity landEntity, int houseDataId)
	{
	}

	private static void SetupHouse(World world, Entity landEntity)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public static Entity GetLandHits(World world, int xi, int yi)
	{
		return null;
	}

	public static Entity GetLandHits(World world, CellComponent cell)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetLandsInView_003Ed__27))]
	public static IEnumerable<Entity> GetLandsInView(World world)
	{
		return null;
	}

	public static bool IsLandInView(World world, LandComponent land)
	{
		return false;
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawLandBoard(Graphics g, int value, int x, int y, string text)
	{
	}

	public Entity SearchLand(int id)
	{
		return null;
	}

	public Entity SearchLand(int xi, int yi)
	{
		return null;
	}

	public IEnumerable<Entity> SearchLands(Entity town, params int[] houseCategories)
	{
		return null;
	}

	public IEnumerable<Entity> SearchLandsHit(Rect rect)
	{
		return null;
	}

	public bool IsThereLandOfCategory(Entity town, int houseCategory)
	{
		return false;
	}

	public IEnumerable<Entity> SearchLandsTypeOf(Entity town, int houseType)
	{
		return null;
	}

	public Entity FindTown(Entity land)
	{
		return null;
	}

	public bool DestroyLand(Entity land)
	{
		return false;
	}

	public void DestroyLastSelectedLand()
	{
	}

	public Entity GetLastSelectLand()
	{
		return null;
	}

	public static Entity SearchMapChip(Entity landEntity, int type, int category)
	{
		return null;
	}

	public static IEnumerable<Entity> GetMapChips(Entity land, params int[] categories)
	{
		return null;
	}

	public static Parameter GetMaterialPlaceParameter(World world, Entity LandEntity)
	{
		return null;
	}

	public int CountHouseOf(HouseData data)
	{
		return 0;
	}

	public static bool IsHouseowner(Entity resident)
	{
		return false;
	}

	public static bool IsLodger(Entity resident)
	{
		return false;
	}

	public static bool CheckFurniturePlacementNum(Entity land, Func<HouseData, int[]> getMaxPlacementNums, Func<Entity, bool> countPredicate)
	{
		return false;
	}

	public static bool IsInLand(CellComponent cell, Entity land)
	{
		return false;
	}

	public IEnumerable<Entity> EnumerateLandsHasAvailableStudio(Entity town, int houseCategory, int ownerJobGroupId)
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
