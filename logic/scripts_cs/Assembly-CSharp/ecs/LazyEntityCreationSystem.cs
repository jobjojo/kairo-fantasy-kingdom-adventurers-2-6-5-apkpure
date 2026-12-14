using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class LazyEntityCreationSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private enum CreationType
	{
		Human = 0,
		EnemyMonster = 1,
		AllyMonster = 2
	}

	private struct LazyEntityCreation(CreationType creationType, int[] parameters)
	{
		public readonly CreationType CreationType = CreationType.Human;

		public readonly int[] Parameters = null;
	}

	private Queue<LazyEntityCreation> queue_;

	public LazyEntityCreationSystem(World world)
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

	private void CreateHuman(LazyEntityCreation creation)
	{
	}

	private void CreateEnemyMonster(LazyEntityCreation creation)
	{
	}

	private void CreateAllyMonster(LazyEntityCreation creation)
	{
	}

	public void EnqueueHumanCreation(float x, float y, float z, int dir, int jobId, int gender, int animSet, int flag)
	{
	}

	public void EnqueueEnemyMonsterCreation(float x, float y, float z, int dir, int dataId, int rank, int level, int maxLevel, int flag, int areaIndexX, int areaIndexY)
	{
	}

	public void EnqueueAllyMonsterCreation(float x, float y, float z, int dir, int dataId, int rank, int level, int maxLevel, int flag)
	{
	}
}
