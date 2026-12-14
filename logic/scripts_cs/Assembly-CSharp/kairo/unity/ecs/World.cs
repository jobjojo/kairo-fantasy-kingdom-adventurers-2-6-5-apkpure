using System;
using System.Collections.Generic;
using data;
using ecs;
using java.io;
using kairo.unity.ui;

namespace kairo.unity.ecs;

public class World
{
	private Entity camera_;

	private Entity kingdomEntity_;

	private MapComponent map_;

	public readonly string Name;

	private readonly EntityManager entityManager_;

	private readonly SystemManager systemManager_;

	private readonly EventManager eventManager_;

	private bool isLoaded_;

	public HashSet<Entity> visibleEntities_;

	public int lastDrawCounts_;

	public Entity camera => null;

	public Entity kingdomEntity => null;

	public MapComponent map => null;

	public EntityManager entityManager => null;

	public SystemManager systemManager => null;

	public EventManager eventManager => null;

	public bool isLoaded => false;

	public bool Active { get; set; }

	public void AddEventHandler<T>(EventType eventType, EventHandler<T> handler)
	{
	}

	public void AddEventHandler<T1, T2>(EventType eventType, EventHandler<T1, T2> handler)
	{
	}

	public void RemoveEventHandler<T>(EventType eventType, EventHandler<T> handler)
	{
	}

	public void RemoveEventHandler<T1, T2>(EventType eventType, EventHandler<T1, T2> handler)
	{
	}

	public void Send<T>(EventType eventType, T e)
	{
	}

	public void Send<T1, T2>(EventType eventType, T1 e1, T2 e2)
	{
	}

	public Entity CreateCamera()
	{
		return null;
	}

	public Entity CreateMap(int width, int height, int sizeW, int sizeH, int stepX, int stepZ, int areaWidth, int areaHeight, Entity[][] mapChips = null, Entity[][] areas = null, ModifyState[] modifyStates = null)
	{
		return null;
	}

	public Entity CreateMapChip(int xi, int yi, int y, int res, int sebId, int sebLayer, int frame, int texId, int stepX, int stepZ, bool animation, int dataId, int extraDepth = 0, int limitLevel = 0)
	{
		return null;
	}

	public Entity CreateFurniture(int xi, int yi, int y, int res, int sebId, int texId, int stepX, int stepZ, bool animation, int dataId, int dir, int limitLevel)
	{
		return null;
	}

	public Entity CreateNature(int xi, int yi, float y, int res, int sebId, int texId, int stepX, int stepZ, bool animation)
	{
		return null;
	}

	public Entity CreateWall(int xi, int yi, int y, int res, int sebId, int texId, int stepX, int stepZ, int dir, bool adjustDepth = true)
	{
		return null;
	}

	public Entity CreateBarrier(int xi, int yi, int y, int res, int sebId, int frame, int texId, int stepX, int stepZ)
	{
		return null;
	}

	public Entity CreateEntranceDoor(int xi, int yi, int y, int res, int sebId, int frame, int texId, int stepX, int stepZ, int dir)
	{
		return null;
	}

	public Entity CreateHuman(float x, float y, float z, int dir, int jobId, int gender, int flag = 0, Entity townEntity = null, bool isDraft = false, bool isAdventurer = false, int level = -1, bool isAlly = true, int[][] initParamLevels = null, int initPotentialLevel = 1)
	{
		return null;
	}

	private Entity CreateMonster(float x, float y, float z, int dir, int monsterId, int rank = 1, int level = 1, int maxLevel = 5000, int flag = 0, bool isDraft = false)
	{
		return null;
	}

	public Entity CreateEnemyMonster(float x, float y, float z, int dir, int monsterId, Entity enemybase = null, int rank = 1, int level = 1, int maxLevel = 5000, int flag = 0, int areaIndexX = 0, int areaIndexY = 0, bool isDraft = false)
	{
		return null;
	}

	public Entity CreateAllyMonster(float x, float y, float z, int dir, int monsterId, int rank, int level, int maxLevel, int flag = 0, bool isDraft = false)
	{
		return null;
	}

	public Entity CreateAnimal(float x, float y, float z, int dir, int monsterId, Entity feed = null, int rank = 1, int level = 1, int maxLevel = 5000, int flag = 0, int areaIndexX = 0, int areaIndexY = 0, bool isDraft = false)
	{
		return null;
	}

	public Entity CreateBuilding(int xi, int yi, int y, int res, int sebId, int sebLayer, int texId, int stepX, int stepZ, bool animation, int dataId, int dir, int limitLevel)
	{
		return null;
	}

	public Entity CreateButton(int x, int y, int res, int sebId, int frame, int id, int value, bool dynamic, bool autoDestroy = true, int scale = 100, string text = null, int textOffsetX = 0, int textOffsetY = 0, Entity parent = null, int offsetX = 0, int offsetY = 0, bool uniqueValue = false)
	{
		return null;
	}

	public Entity CreateFukidashi(Entity target, int fukiType, BalloonFlags flag, int maxFrame = 20)
	{
		return null;
	}

	public Entity _CreateFukidashi(Entity target, int fukiType, int maxFrame, int x, int y, int xi, int yi, int res, int sebId, BalloonFlags flag, int stepX, int stepZ)
	{
		return null;
	}

	public Entity CreateGauge(Entity target, int gaugeType, int fromPt, int toPt, int maxPt, int imgId, int maxFrame = 20, int flag = 0, int option = 0, int option2 = 0)
	{
		return null;
	}

	public Entity _CreateGauge(Entity target, int gaugeType, int fromPt, int toPt, int maxPt, int maxFrame, int x, int y, int xi, int yi, int res, int sebId, int imgId, int stepX, int stepZ, int flag = 0, int option = 0, int option2 = 0)
	{
		return null;
	}

	public Entity CreateDummyGround(int xi, int yi, int frameToDestroy)
	{
		return null;
	}

	public Entity CreateMaterial(float x, float y, float z, int dataId, int num)
	{
		return null;
	}

	public Entity CreateEffect(float x, float y, float z, int type, int value1, int res = -1, int sebId = 0, bool depth = false, bool loop = false, int maxFrame = 0, int frame = 0, Entity parent = null, int imgId = -1, bool anim = true, int value2 = 0, int scale = 100)
	{
		return null;
	}

	public Entity CreateEffect(float x, float y, float z, int effectId, bool loop = false, int scale = 100)
	{
		return null;
	}

	public Entity CreateGadget(Entity parent, int res, int sebId, int frame = 0, bool anim = true, float offsetX = 0f, float offsetY = 0f, float offsetZ = 0f)
	{
		return null;
	}

	public Entity CreateKingdom()
	{
		return null;
	}

	public Entity CreateProduct(float x, float y, float z, int dataType, int dataId, int stockNum = 1)
	{
		return null;
	}

	public Entity CreateTreasure(float x, float y, float z, int dataId)
	{
		return null;
	}

	public Entity CreateArea(int dataId, int state, long powId = -1L)
	{
		return null;
	}

	public Entity CreateProjectile(float x, float y, float z, int sebId, int imgId)
	{
		return null;
	}

	public Entity CreateProjectile(float x, float y, float z, SkillData skill)
	{
		return null;
	}

	public Entity CreateEgg(float x, float y, float z, int dataId, int monsterDataId, int monsterLevel)
	{
		return null;
	}

	public World(string name, int componentTypesCount, Type entityManagerType)
	{
	}

	public void Init()
	{
	}

	public void Destroy()
	{
	}

	public Entity CreateEntity(int type = 0, bool isDraft = false)
	{
		return null;
	}

	public void DestroyEntity(Entity entity)
	{
	}

	public void DestroyEntity(long id)
	{
	}

	public void DestroyEntities(IEnumerable<Entity> entities, Entity exclude = null)
	{
	}

	public World AddSystems(params BaseSystem[] systems)
	{
		return null;
	}

	public World AddSystem(BaseSystem system)
	{
		return null;
	}

	public T GetSystem<T>() where T : BaseSystem
	{
		return null;
	}

	public Subset GetSubSet(IFilter filter)
	{
		return null;
	}

	public Subset GetSubSet(int componentType)
	{
		return null;
	}

	public void Update(int frameCount)
	{
	}

	public void LateUpdate()
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void DynamicDraw(Graphics g)
	{
	}

	private void AddEventHandler<T>(int eventType, EventHandler<T> handler)
	{
	}

	private void AddEventHandler<T1, T2>(int eventType, EventHandler<T1, T2> handler)
	{
	}

	private void RemoveEventHandler<T>(int eventType, EventHandler<T> handler)
	{
	}

	private void RemoveEventHandler<T1, T2>(int eventType, EventHandler<T1, T2> handler)
	{
	}

	private void Send<T>(int eventType, T e)
	{
	}

	private void Send<T1, T2>(int eventType, T1 e1, T2 e2)
	{
	}

	public void EnableSystem<T>() where T : BaseSystem
	{
	}

	public void DisableSystem<T>() where T : BaseSystem
	{
	}

	public Entity GetEntity(long id)
	{
		return null;
	}

	public bool IsNullOrDestroyed(long id)
	{
		return false;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
