using System.Collections.Generic;
using UnityEngine;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class ProjectilePhysicsSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private const float G = 9.81f;

	private static GameObject gameObject_;

	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> landedEntities_;

	public ProjectilePhysicsSystem(World world)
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

	public static Entity Fire(Entity e, kairo.unity.math.Vector3 arrivalPos, float xAxisSpeed, Entity parent = null)
	{
		return null;
	}

	public static Entity Shoot(Entity e, kairo.unity.math.Vector3 startPos, kairo.unity.math.Vector3 targetPos, float speed, Entity parent = null)
	{
		return null;
	}

	private static Entity ShootFixedSpeedInPlaneDirection(Entity e, UnityEngine.Vector3 startPos, UnityEngine.Vector3 targetPos, float speed, Entity parent = null)
	{
		return null;
	}

	private static Entity ShootFixedTime(Entity e, UnityEngine.Vector3 startPos, UnityEngine.Vector3 targetPos, float time, Entity parent = null)
	{
		return null;
	}

	private static float CalcVectorFromTime(UnityEngine.Vector3 startPos, UnityEngine.Vector3 targetPos, float time)
	{
		return 0f;
	}

	private static float CalcAngleFromTime(UnityEngine.Vector3 startPos, UnityEngine.Vector3 targetPos, float time)
	{
		return 0f;
	}

	private static Vector2 CalcVectorXYFromTime(UnityEngine.Vector3 startPos, UnityEngine.Vector3 targetPos, float time)
	{
		return default;
	}

	private static UnityEngine.Vector3 ConvertVectorToVector3(float v0, float angle, UnityEngine.Vector3 startPos, UnityEngine.Vector3 targetPos)
	{
		return default;
	}

	public void Pause(bool pauseStatus)
	{
	}
}
