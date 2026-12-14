using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;
using kairo.unity.util;

namespace ecs;

[NotSerialized]
public class DefeatBonusSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem, ISerializable
{
	private struct DefeatData_t(int frame, int monsterId, string rewardText)
	{
		public int frame = 0;

		public int monsterId = 0;

		public string rewardText = null;
	}

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private int[] defeatList_;

	[NotSerialized]
	private List<DefeatData_t> sidePopup_;

	public DefeatBonusSystem(World world)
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

	public void AddPopup(int monsterId, string rewardText)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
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
