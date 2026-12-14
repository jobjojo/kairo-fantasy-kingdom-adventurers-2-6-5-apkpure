using kairo.unity.util;

namespace data;

public class Data
{
	private static readonly Data instance_;

	public ItemGroupData[] itemGroupData_;

	public StringData[] stringData_;

	public CharaData[] charaData_;

	public TalkData[] talkData_;

	public ManualData[] manualData_;

	public HintsData[] hintsData_;

	public TutorialData[] tutorialData_;

	public EventMessageData[] eventMessageData_;

	public EventData[] eventData_;

	public ItemData[] itemData_;

	public CampaignData[] campaignData_;

	public TrophyData[] trophyData_;

	public TreasureData[] treasureData_;

	public MissionData[] missionData_;

	public BalloonData[] balloonData_;

	public MapChipData[] mapChipData_;

	public FacilityData[] facilityData_;

	public SlotData[] slotData_;

	public MaterialShopData[] materialShopData_;

	public AreaData[] areaData_;

	public TerrainData[] terrainData_;

	public DungeonData[] dungeonData_;

	public HouseData[] houseData_;

	public SurveyData[] surveyData_;

	public ResearchData[] researchData_;

	public MonsterData[] monsterData_;

	public SpecialBossData[] specialBossData_;

	public GuerrillaData[] guerrillaData_;

	public EggData[] eggData_;

	public MaterialData[] materialData_;

	public JobData[] jobData_;

	public JobGroupData[] jobGroupData_;

	public EquipData[] equipData_;

	public ExchangeData[] exchangeData_;

	public SkillData[] skillData_;

	public ValuableData[] valuableData_;

	public GachaJobData[] gachaJobData_;

	public GachaChipData[] gachaChipData_;

	public GachaEquipData[] gachaEquipData_;

	public GachaItemData[] gachaItemData_;

	public GachaFriendData[] gachaFriendData_;

	public RankData[] rankData_;

	public PvPBattleData[] pvPBattleData_;

	public ExpData[] expData_;

	public NameData[] nameData_;

	public WarehouseData[] warehouseData_;

	public VehicleData[] vehicleData_;

	public CollectionData[] collectionData_;

	public WallData[] wallData_;

	public JobPairData[] jobPairData_;

	public static Data instance => null;

	public static int num => 0;

	public static ItemGroupData[] itemGroupData => null;

	public static StringData[] stringData => null;

	public static CharaData[] charaData => null;

	public static TalkData[] talkData => null;

	public static ManualData[] manualData => null;

	public static HintsData[] hintsData => null;

	public static TutorialData[] tutorialData => null;

	public static EventMessageData[] eventMessageData => null;

	public static EventData[] eventData => null;

	public static ItemData[] itemData => null;

	public static CampaignData[] campaignData => null;

	public static TrophyData[] trophyData => null;

	public static TreasureData[] treasureData => null;

	public static MissionData[] missionData => null;

	public static BalloonData[] balloonData => null;

	public static MapChipData[] mapChipData => null;

	public static FacilityData[] facilityData => null;

	public static SlotData[] slotData => null;

	public static MaterialShopData[] materialShopData => null;

	public static AreaData[] areaData => null;

	public static TerrainData[] terrainData => null;

	public static DungeonData[] dungeonData => null;

	public static HouseData[] houseData => null;

	public static SurveyData[] surveyData => null;

	public static ResearchData[] researchData => null;

	public static MonsterData[] monsterData => null;

	public static SpecialBossData[] specialBossData => null;

	public static GuerrillaData[] guerrillaData => null;

	public static EggData[] eggData => null;

	public static MaterialData[] materialData => null;

	public static JobData[] jobData => null;

	public static JobGroupData[] jobGroupData => null;

	public static EquipData[] equipData => null;

	public static ExchangeData[] exchangeData => null;

	public static SkillData[] skillData => null;

	public static ValuableData[] valuableData => null;

	public static GachaJobData[] gachaJobData => null;

	public static GachaChipData[] gachaChipData => null;

	public static GachaEquipData[] gachaEquipData => null;

	public static GachaItemData[] gachaItemData => null;

	public static GachaFriendData[] gachaFriendData => null;

	public static RankData[] rankData => null;

	public static PvPBattleData[] pvPBattleData => null;

	public static ExpData[] expData => null;

	public static NameData[] nameData => null;

	public static WarehouseData[] warehouseData => null;

	public static VehicleData[] vehicleData => null;

	public static CollectionData[] collectionData => null;

	public static WallData[] wallData => null;

	public static JobPairData[] jobPairData => null;

	static Data()
	{
	}

	private Data()
	{
	}

	public static Data GetInstance()
	{
		return null;
	}

	public void Load(byte[] data, ref int count)
	{
	}

	public void Load(JarInflater jar, ref int count)
	{
	}

	public void Load(string[][] data, ref int count)
	{
	}

	public T[] LoadData<T>(string[] data) where T : BaseData, new()
	{
		return null;
	}

	public Type[] AdjustData<Type>(Type[] dats) where Type : BaseData
	{
		return null;
	}

	public void InitAllData()
	{
	}

	public static BaseData[] GetData(int type)
	{
		return null;
	}
}
