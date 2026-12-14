using System.Collections.Generic;
using System.Runtime.CompilerServices;
using data;
using ecs;
using java.io;
using kairo.unity.ai;
using kairo.unity.math;
using model.skill;
using parameter;

namespace kairo.unity.ecs;

public abstract class Entity
{
	public delegate void ComponentAddedEvent(Entity entity, int componentType, IComponent component);

	public delegate void ComponentRemovedEvent(Entity entity, int componentType, IComponent component);

	public delegate void ComponentChangedEvent(Entity entity, int componentType, IComponent oldComponent, IComponent newComponent);

	public class EqualityComparer : IEqualityComparer<Entity>
	{
		public static EqualityComparer instance_;

		static EqualityComparer()
		{
		}

		public bool Equals(Entity x, Entity y)
		{
			return false;
		}

		public int GetHashCode(Entity obj)
		{
			return 0;
		}
	}

	private static Stack<AIComponent> AIComponents_;

	private static Stack<AllyComponent> allyComponents_;

	private static readonly Stack<AnimationComponent> animationComponent_;

	private static Stack<AreaComponent> areaComponents_;

	private static Stack<AttackComponent> attackComponents_;

	private static Stack<BattleComponent> battleComponents_;

	private static Stack<BlockComponent> blockComponents_;

	private static Stack<ButtonComponent> buttonComponents_;

	private static readonly Stack<CellComponent> cellComponents_;

	private static Stack<ColorComponent> colorComponents_;

	private static readonly Stack<ConstructionComponent> constructionComponents_;

	private static Stack<DirectionComponent> directionComponents_;

	private static Stack<EffectComponent> effectComponents_;

	private static Stack<EggComponent> eggComponents_;

	private static Stack<EnemyComponent> enemyComponents_;

	private static Stack<EquipComponent> equipComponents_;

	private static Stack<FacilityComponent> facilityComponents_;

	private static Stack<FukidashiComponent> fukidashiComponents_;

	private static Stack<GarbageComponent> garbageComponents_;

	private static Stack<GatherableComponent> gatherableComponents_;

	private static Stack<GaugeComponent> GaugeComponents_;

	private static Stack<HumanComponent> HumanComponents_;

	private static readonly Stack<ImageComponent> imageComponents_;

	private static readonly InvisibleComponent invisibleComponent_;

	private static Stack<KingdomComponent> kingdomComponents_;

	private static Stack<LandComponent> landComponents_;

	private static readonly Stack<MapChipComponent> mapChipComponents_;

	private static Stack<MapChipRectComponent> MapChipRectComponents_;

	private static readonly Stack<MapComponent> mapComponents_;

	private static Stack<MaterialComponent> materialComponents_;

	private static readonly Stack<MiningComponent> miningComponents_;

	private static Stack<ModifyAnimationComponent> ModifyAnimationComponents_;

	private static Stack<MonsterComponent> monsterComponents_;

	private static Stack<OwnerPlayerComponent> ownerPlayerComponents_;

	private static readonly Stack<ParameterComponent> parameterComponents_;

	private static Stack<PositionComponent> positionComponents_;

	private static Stack<ProductComponent> productComponents_;

	private static Stack<ProjectileComponent> projectileComponents_;

	private static Stack<QueueComponent> QueueComponents_;

	private static Stack<ResidentComponent> residentComponents_;

	private static Stack<SebComponent> sebComponents_;

	private static Stack<SkillComponent> skillComponents_;

	private static Stack<SpeedComponent> speedComponents_;

	private static Stack<StockComponent> stockComponents_;

	protected static readonly SyncAnimationComponent syncAnimationComponent_;

	private static readonly Stack<TownComponent> townComponents_;

	private static Stack<TreasureComponent> treasureComponents_;

	private static Stack<TriggerComponent> triggerComponents_;

	private static readonly VisibleComponent visibleComponent_;

	private static Stack<VisitorComponent> visitorComponents_;

	public const sbyte FLAG_NOT_SERIALIZE = 1;

	public const sbyte FLAG_DESTROYED = 2;

	[CompilerGenerated]
	private ComponentAddedEvent m_OnComponentAdded;

	[CompilerGenerated]
	private ComponentRemovedEvent m_OnComponentRemoved;

	[CompilerGenerated]
	private ComponentChangedEvent m_OnComponentChanged;

	protected long id_;

	protected World world_;

	protected sbyte flag_;

	public AIComponent ai => null;

	public bool hasAI => false;

	public AllyComponent ally => null;

	public bool hasAlly => false;

	public AnimationComponent animation => null;

	public bool hasAnimation => false;

	public AreaComponent area => null;

	public bool hasArea => false;

	public AttackComponent attack => null;

	public bool hasAttack => false;

	public BattleComponent battle => null;

	public bool hasbattle => false;

	public BlockComponent block => null;

	public bool hasBlock => false;

	public ButtonComponent button => null;

	public bool hasButton => false;

	public CameraComponent camera => null;

	public CellComponent cell => null;

	public bool hasCell => false;

	public ColorComponent color => null;

	public bool hasColor => false;

	public ConstructionComponent construction => null;

	public bool hasConstruction => false;

	public DepthComponent depth => null;

	public bool hasDepth => false;

	public DirectionComponent direction => null;

	public bool hasDirection => false;

	public EffectComponent effect => null;

	public bool hasEffect => false;

	public EggComponent egg => null;

	public bool hasEgg => false;

	public EnemyComponent enemy => null;

	public bool hasEnemy => false;

	public EquipComponent equip => null;

	public bool hasEquip => false;

	public FacilityComponent facility => null;

	public bool hasFacility => false;

	public FukidashiComponent fukidashi => null;

	public bool hasFukidashi => false;

	public GarbageComponent garbage => null;

	public bool hasGarbage => false;

	public GatherableComponent gatherable => null;

	public bool hasGatherable => false;

	public GaugeComponent gauge => null;

	public bool hasGauge => false;

	public HumanComponent human => null;

	public bool hasHuman => false;

	public ImageComponent image => null;

	public bool hasImage => false;

	public InvisibleComponent invisible => null;

	public bool hasInvisible => false;

	public KingdomComponent kingdom => null;

	public bool hasKingdom => false;

	public LandComponent land => null;

	public bool hasLand => false;

	public MapChipComponent mapChip => null;

	public bool hasMapChip => false;

	public MapChipRectComponent mapChipRect => null;

	public bool hasMapChipRect => false;

	public MapComponent map => null;

	public MaterialComponent material => null;

	public bool hasMaterial => false;

	public MiningComponent mining => null;

	public bool hasMining => false;

	public ModifyAnimationComponent modifyAnimation => null;

	public bool hasModifyAnimation => false;

	public MonsterComponent monster => null;

	public bool hasMonster => false;

	public OwnerPlayerComponent ownerPlayer => null;

	public bool hasOwnerPlayer => false;

	public ParameterComponent parameter => null;

	public bool hasParameter => false;

	public PositionComponent position => null;

	public bool hasPosition => false;

	public ProductComponent product => null;

	public bool hasProduct => false;

	public ProjectileComponent projectile => null;

	public bool hasProjectile => false;

	public QueueComponent queue => null;

	public bool hasQueue => false;

	public ResidentComponent resident => null;

	public bool hasResident => false;

	public SebComponent seb => null;

	public bool hasSeb => false;

	public SkillComponent skill => null;

	public bool hasSkill => false;

	public SpeedComponent speed => null;

	public bool hasSpeed => false;

	public StockComponent stock => null;

	public bool hasStock => false;

	public SyncAnimationComponent syncAnimation => null;

	public bool hasSyncAnimation => false;

	public TownComponent town => null;

	public bool hasTown => false;

	public TreasureComponent treasure => null;

	public bool hasTreasure => false;

	public TriggerComponent trigger => null;

	public bool hasTrigger => false;

	public VisibleComponent visible => null;

	public bool hasVisible => false;

	public VisitorComponent visitor => null;

	public bool hasVisitor => false;

	public World world => null;

	public long id => 0L;

	public bool isDraft => false;

	public bool isDestroyed => false;

	public abstract int type { get; }

	public event ComponentAddedEvent OnComponentAdded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event ComponentRemovedEvent OnComponentRemoved
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event ComponentChangedEvent OnComponentChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public Entity AddAI(int state = 0, List<int[]> scripts = null, BlackboardInt bi = null, BlackboardLong bl = null, Queue<Vector2D<int>> path = null)
	{
		return null;
	}

	public Entity RemoveAI()
	{
		return null;
	}

	public Entity AddAlly()
	{
		return null;
	}

	public Entity RemoveAlly()
	{
		return null;
	}

	public Entity AddAnimation(int rate = 1, int backupBehavior = -1)
	{
		return null;
	}

	public Entity RemoveAnimation()
	{
		return null;
	}

	public Entity AddArea(int dataId, int state, long powId = -1L)
	{
		return null;
	}

	public Entity RemoveArea()
	{
		return null;
	}

	public Entity AddAttack(int skillDataId = -1)
	{
		return null;
	}

	public Entity RemoveAttack()
	{
		return null;
	}

	public Entity AddBattle(Queue<Entity> opponents = null, HashSet<Entity> allOpponents = null)
	{
		return null;
	}

	public Entity RemoveBattle()
	{
		return null;
	}

	public Entity AddBlock(int townId, List<Entity> entities = null)
	{
		return null;
	}

	public Entity RemoveBlock()
	{
		return null;
	}

	public Entity AddButton(int id = 0, int value = 0, bool dynamic = false, bool autoDestroy = true, int scale = 100, string text = null, int textOffsetX = 0, int textOffsetY = 0, Entity parent = null, int offsetX = 0, int offsetY = 0)
	{
		return null;
	}

	public Entity RemoveButton()
	{
		return null;
	}

	public Entity AddCamera(int angle = 0, int scale = 100)
	{
		return null;
	}

	public Entity AddCell(int xi = 0, int yi = 0, Entity parent = null)
	{
		return null;
	}

	public Entity RemoveCell()
	{
		return null;
	}

	public Entity ChangeCell(int xi = 0, int yi = 0, Entity parent = null, List<Entity> children = null)
	{
		return null;
	}

	public Entity AddColor(int r = 0, int g = 0, int b = 0, int a = 255)
	{
		return null;
	}

	public Entity RemoveColor()
	{
		return null;
	}

	public Entity AddConstruction(int mapChipDataId = 0, int dir = 0, List<Vector2D<int>> range = null, List<int> oldMapChipDataIds = null, int passingFrame = 0, int endFrame = 0, int sebId = 0, int sebRes = 0, int sebFrame = 0, int sebLayer = -1, int overrideUnitWidht = -1, int overrideUnitHeight = -1, int workerId = -1, int parentXi = 0, int parentYi = 0)
	{
		return null;
	}

	public Entity RemoveConstruction()
	{
		return null;
	}

	public Entity AddDepth(int depth = 0, int extra = 0)
	{
		return null;
	}

	public Entity AddDirection(int dir = 0)
	{
		return null;
	}

	public Entity RemoveDirection()
	{
		return null;
	}

	public Entity AddEffect(int type, int value1, int value2, bool depth, int frame = 0, int maxFrame = 0, Entity parent = null, int scale = 100)
	{
		return null;
	}

	public Entity RemoveEffect()
	{
		return null;
	}

	public Entity AddEgg(int dataId, int rank, int level, int monsterDataId = -1, int exp = 0, int itemChargeNum = 0, long hatchTimeMillis = 0L)
	{
		return null;
	}

	public Entity RemoveEgg()
	{
		return null;
	}

	public Entity AddEnemy(Entity enemyBase = null, int areaIndexX = 0, int areaIndexY = 0)
	{
		return null;
	}

	public Entity RemoveEnemy()
	{
		return null;
	}

	public Entity AddEquip(int[] dataIds)
	{
		return null;
	}

	public Entity RemoveEquip()
	{
		return null;
	}

	public Entity Addfacility(int dataId = 0, long upgradeFinishTimeMillis = 0L, long recoveryFinishTimeMillis = 0L, Entity belongTown = null, Entity parent = null, int flag = 0, Entity[] staffs = null, FacilityComponent.AroundEffectCache[] aroundEffects = null)
	{
		return null;
	}

	public Entity Removefacility()
	{
		return null;
	}

	public Entity AddFukidashi(int id, int type, Entity parent, int frameMax)
	{
		return null;
	}

	public Entity RemoveFukidashi()
	{
		return null;
	}

	public Entity AddGarbage(int frameToDestroy)
	{
		return null;
	}

	public Entity RemoveGarbage()
	{
		return null;
	}

	public Entity AddGatherable(Entity carrier = null, int lifeFrame = 12000, Entity town = null)
	{
		return null;
	}

	public Entity RemoveGatherable()
	{
		return null;
	}

	public Entity AddGauge(int type, int fromPoint, int toPoint, int maxPoint, Entity parent, int frameMax, int flag = 0, int option = 0, int option2 = 0)
	{
		return null;
	}

	public Entity RemoveGauge()
	{
		return null;
	}

	public Entity AddHuman(int[] frontResIds = null, int[] frontImgIds = null, int[] backResIds = null, int[] backImgIds = null, string name = "", int jobId = 0, int gender = 0, int explorerCount = 0, int[] imgIds = null, int explorerId = -1, int staffId = -1)
	{
		return null;
	}

	public Entity RemoveHuman()
	{
		return null;
	}

	public Entity AddImage(int texId, int resId = -1, int texU = -1, int texV = -1, int texW = -1, int texH = -1)
	{
		return null;
	}

	public Entity AddImage(int[] texIds, int[] resId = null)
	{
		return null;
	}

	public Entity AddImage(int[] texIds, int[] resIds, int[] texU, int[] texV, int[] texW, int[] texH)
	{
		return null;
	}

	public Entity RemoveImage()
	{
		return null;
	}

	public Entity AddInvisible()
	{
		return null;
	}

	public Entity RemoveInvisible()
	{
		return null;
	}

	public Entity AddKingdom(int peaceRate = 0)
	{
		return null;
	}

	public Entity RemoveKingdom()
	{
		return null;
	}

	public Entity AddLand(int id = 0, int size = 0, int houseId = 0, int xi = 0, int yi = 0, int width = 0, int height = 0, int flag = 0, List<Entity> residents = null, List<Entity> furnitures = null)
	{
		return null;
	}

	public Entity RemoveLand()
	{
		return null;
	}

	public Entity AddMapChip(int dataId = 0)
	{
		return null;
	}

	public Entity RemoveMapChip()
	{
		return null;
	}

	public Entity AddMapChipRect(int xi = 0, int yi = 0, int width = 0, int height = 0)
	{
		return null;
	}

	public Entity RemoveMapChipRect()
	{
		return null;
	}

	public Entity AddMap(int width = 0, int height = 0, int sizeW = 0, int sizeH = 0, int stepX = 0, int stepZ = 0, int areaWidth = 0, int areaHeight = 0, Entity[][] mapChips = null, Entity[][] areas = null, ModifyState[] modifyStates = null)
	{
		return null;
	}

	public Entity RemoveMap()
	{
		return null;
	}

	public Entity AddMaterial(int dataId)
	{
		return null;
	}

	public Entity RemoveMaterial()
	{
		return null;
	}

	public Entity AddMining(long lastUpdateTimeMillis = 0L, long lastCollectTimeMillis = 0L)
	{
		return null;
	}

	public Entity RemoveMining()
	{
		return null;
	}

	public Entity AddModifyAnimation(ModifyAnimationComponent.Type type = ModifyAnimationComponent.Type.Pop, float x = 0f, float y = 0f, float z = 0f, float scaleX = 1f, float scaleY = 1f, int angle = 0, int frame = 0, int maxFrame = 0, int anchor = 0, bool destroy = false, bool loop = false, int alpha = 255)
	{
		return null;
	}

	public Entity RemoveModifyAnimation()
	{
		return null;
	}

	public Entity AddMonster(int dataId, int rank, int level, int maxLevel, int elapsedFrames = 0, int exp = 0, int flag = 0)
	{
		return null;
	}

	public Entity RemoveMonster()
	{
		return null;
	}

	public Entity AddOwnerPlayer(string friendid, string name, int stayLife, int[] equipLevels)
	{
		return null;
	}

	public Entity RemoveOwnerPlayer()
	{
		return null;
	}

	public Entity AddParameter(ParamSet paramSet, List<Entity> extras = null)
	{
		return null;
	}

	public Entity RemoveParameter()
	{
		return null;
	}

	public Entity AddPosition(float x = 0f, float y = 0f, float z = 0f, float offsetX = 0f, float offsetY = 0f, float offsetZ = 0f, Entity parent = null)
	{
		return null;
	}

	public Entity RemovePosition()
	{
		return null;
	}

	public Entity AddProduct(int dataType, int dataId)
	{
		return null;
	}

	public Entity RemoveProduct()
	{
		return null;
	}

	public Entity AddProjectile(Vector3 start, Vector3 end, int speed, int maxHeight, int maxFrame, int frame = 0, Entity parent = null)
	{
		return null;
	}

	public Entity RemoveProjectile()
	{
		return null;
	}

	public Entity AddQueue(int qId, int qType, int qXi, int qYi, int qWait = -1)
	{
		return null;
	}

	public Entity RemoveQueue()
	{
		return null;
	}

	public Entity AddResident(Entity town, Entity land = null, HashSet<Entity> usedFurnituresOneday = null, HashSet<Entity> usedOutdoorFacilityOneday = null, HashSet<Entity> useShopsOneday = null)
	{
		return null;
	}

	public Entity RemoveResident()
	{
		return null;
	}

	public Entity AddSeb(int res, int id, int frame = 0, int layer = -1)
	{
		return null;
	}

	public Entity AddSeb(int res, int id, int frame, int[] layers)
	{
		return null;
	}

	public Entity RemoveSeb()
	{
		return null;
	}

	public Entity AddSkill(int maxSlotNum, List<int> dataIds = null, List<int> invocationLevels = null, List<InvokingSkill> invokingSkills = null)
	{
		return null;
	}

	public Entity RemoveSkill()
	{
		return null;
	}

	public Entity AddSpeed(float vx = 0f, float vy = 0f, float vz = 0f)
	{
		return null;
	}

	public Entity RemoveSpeed()
	{
		return null;
	}

	public Entity AddStock(int num = 0, int anchor = 0)
	{
		return null;
	}

	public Entity RemoveStock()
	{
		return null;
	}

	public Entity AddSyncAnimation()
	{
		return null;
	}

	public Entity RemoveSyncAnimation()
	{
		return null;
	}

	public Entity Addtown(int id, int xi, int yi, int width, int height, Entity townhall, List<Entity> territoryChips = null, Parameter rank = null, string name = "カイロくん帝国", int lossCount = 0, int flag = 0)
	{
		return null;
	}

	public Entity Removetown()
	{
		return null;
	}

	public Entity AddTreasure(int dataId, bool isOpenable = true, Queue<TreasureData.TreasureResult> resultQueue = null)
	{
		return null;
	}

	public Entity RemoveTreasure()
	{
		return null;
	}

	public Entity AddTrigger(Entity dependencyEntity = null, int stayingEntitiesNum = 0)
	{
		return null;
	}

	public Entity RemoveTrigger()
	{
		return null;
	}

	public Entity AddVisible()
	{
		return null;
	}

	public Entity RemoveVisible()
	{
		return null;
	}

	public Entity AddVisitor(int id, int flag = 0, List<Entity> signboardRoute = null)
	{
		return null;
	}

	public Entity RemoveVisitor()
	{
		return null;
	}

	internal Entity(long id, World world)
	{
	}

	public void Destroy()
	{
	}

	internal void DisposeEvents()
	{
	}

	internal Entity Reuse(long id)
	{
		return null;
	}

	public abstract Entity Add(int componentType, IComponent component);

	public abstract Entity RemoveAll();

	public abstract Entity Remove(int componentType);

	public abstract Entity Change(int componentType, IComponent newComponent);

	public virtual bool Contains(int componentType)
	{
		return false;
	}

	public virtual bool ContainsAll(params int[] componentTypes)
	{
		return false;
	}

	public virtual bool ContainsAny(params int[] componentTypes)
	{
		return false;
	}

	public abstract IComponent GetComponent(int componentType);

	public Entity Clone(World world, bool isDraft = false)
	{
		return null;
	}

	protected abstract void CopyComponents(Entity clone, Entity entity);

	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public abstract void SerializeComponents(OutputStream stream);

	public abstract void DeserializeComponents(InputStream stream);

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnDeserializedComponents()
	{
	}

	protected void OnAddComponent(int componentType, IComponent component)
	{
	}

	protected void OnRemoveComponent(int componentType, IComponent component)
	{
	}

	protected void OnChangeComponent(int componentType, IComponent oldComponent, IComponent newComponent)
	{
	}

	public bool Check(sbyte bit)
	{
		return false;
	}

	public void On(sbyte bit)
	{
	}

	public void Off(sbyte bit)
	{
	}
}
