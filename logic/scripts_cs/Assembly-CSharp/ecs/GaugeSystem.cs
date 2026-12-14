using System.Collections.Generic;
using UnityEngine;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

public class GaugeSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	private static Color[] pxColors_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> removeEntities_;

	static GaugeSystem()
	{
	}

	public GaugeSystem(World world)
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

	public static void updateDispInfo(Entity e)
	{
	}

	public static void DrawGauge(kairo.unity.ui.Graphics g, int x, int y, int imgId, int percent)
	{
	}

	public static void DrawBothGauge(kairo.unity.ui.Graphics g, int x, int y, int plusImgId, int minusImagId, int percent)
	{
	}

	private static int GetImageOffsetX(Image img)
	{
		return 0;
	}

	public static void DrawHorizontalGauge(kairo.unity.ui.Graphics g, int resId, int sebId, int x, int y, int rate, int frame)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(kairo.unity.ui.Graphics g)
	{
	}

	public static void DrawParamGaugeInfo(kairo.unity.ui.Graphics g, int x, int y, int gaugeType, int paramId, int value = 0)
	{
	}

	private static void DrawEquipExpGaugeInfo(kairo.unity.ui.Graphics g, int x, int y, int equipDataId)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
