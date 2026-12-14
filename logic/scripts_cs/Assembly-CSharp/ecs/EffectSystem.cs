using System;
using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

public class EffectSystem : BaseSystem, IUpdateSystem, ISystem, IInitSystem, IDynamicDrawSystem, IDrawable
{
	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> removeEntities_;

	private static Vector2D<int> screenPos_;

	public EffectSystem(World world)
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

	private void UpdateNormalEffect(Entity e)
	{
	}

	private void UpdateDamageNumEffect(Entity e)
	{
	}

	private void UpdateLevelUpEffect(Entity e)
	{
	}

	private void UpdateJumpNumEffect(Entity e)
	{
	}

	private void UpdateWarehouseBalloonEffect(Entity e)
	{
	}

	private void UpdateHowanEffect(Entity e)
	{
	}

	private void UpdateAttackStrEffect(Entity e)
	{
	}

	private void UpdateSkillBalloonEffect(Entity e)
	{
	}

	private void UpdateTrailEffect(Entity e)
	{
	}

	private void UpdateEquipLevelUpEffect(Entity e)
	{
	}

	private void UpdateRecoveryNumEffect(Entity e)
	{
	}

	private void UpdateAroundEffectEffect(Entity e)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawNormalEffect(Graphics g, Entity e)
	{
	}

	private void DrawDamageNumEffect(Graphics g, Entity e)
	{
	}

	private void DrawTimeEffect(Graphics g, Entity e)
	{
	}

	public void DrawNumberEffect(Graphics g, Entity e)
	{
	}

	public void DrawLevelUpEffect(Graphics g, Entity e)
	{
	}

	public static void DrawLevelUpEffect(Graphics g, int x, int y, int frame, int paramId, int newLevel)
	{
	}

	private void DrawJumpNumEffect(Graphics g, Entity e)
	{
	}

	private void DrawWarehouseBalloonEffect(Graphics g, Entity e)
	{
	}

	private void DrawCollectStaminaEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetPointEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetEquipEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetFurnitureEffect(Graphics g, Entity e)
	{
	}

	private void DrawHowanEffect(Graphics g, Entity e)
	{
	}

	private void DrawAttackStrEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetItemEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetValuableEffect(Graphics g, Entity e)
	{
	}

	private void DrawSkillBalloonEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetSkillEffect(Graphics g, Entity e)
	{
	}

	private void DrawTrailEffect(Graphics g, Entity e)
	{
	}

	private void DrawEquipLevelUpEffect(Graphics g, Entity e)
	{
	}

	private void DrawRecoveryNumEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetJobEffect(Graphics g, Entity e)
	{
	}

	private void DrawGetCollectionEffect(Graphics g, Entity e)
	{
	}

	private void DrawAroundEffectEffect(Graphics g, Entity e)
	{
	}

	public Entity[] SearchEffects(Entity parent)
	{
		return null;
	}

	private void UpdateGetEffect(Entity e)
	{
	}

	private void DrawIconAndNum(Graphics g, int x, int y, int num, int effectFrame, Action<int, int> drawIcon)
	{
	}

	private void DrawGetEffect(Graphics g, Entity e, Action<int, int> draw)
	{
	}

	public void RemoveEffects(Entity parent)
	{
	}

	public static Vector2D<int> ToScreenPos(World world, PositionComponent pos)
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
