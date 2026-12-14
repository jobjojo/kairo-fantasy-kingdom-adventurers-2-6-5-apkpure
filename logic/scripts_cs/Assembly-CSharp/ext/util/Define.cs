namespace ext.util;

public class Define
{
	public static class GachaType
	{
		public const int Job = 0;

		public const int Equip = 1;

		public const int Chip = 2;

		public const int Item = 3;

		public const int Friend = 4;
	}

	public const int TEST0 = 123;

	public static readonly int[] TEST1;

	public const long TEST2 = 9999999999L;

	public const float TEST3 = 1.2345f;

	public const double TEST4 = 1.2345;

	public const string TEST5 = "aiueo";

	public static readonly string[] TEST6;

	public const int TEST7 = 0;

	public static readonly int[] TEST8;

	public static readonly int[] EX_CONTENTS_RATE;

	public static readonly string[] EX_CONTENTS_TEXT;

	public static readonly int[] EX_CONTENTS_LOCK_HOUR;

	public const int INITIAL_COIN = 300;

	public const int INITIAL_GRASS = 20;

	public const int INITIAL_WOOD = 20;

	public const int INITIAL_FOOD = 20;

	public const int INITIAL_IRON = 10;

	public const int INITIAL_MAGIC_STONE = 5;

	public const int INITIAL_MAX_GRASS = 25;

	public const int INITIAL_MAX_WOOD = 25;

	public const int INITIAL_MAX_FOOD = 25;

	public const int INITIAL_MAX_IRON = 25;

	public const int INITIAL_MAX_MAGIC_STONE = 25;

	public const int MIN_STAMINA_COLLECTABLE_RATE = 5;

	public const int MAX_FREE_UPGRADE_TIME_SECONDS = 60;

	public const int UPGRADE_COST_PER_MINUTE = 10;

	public const string UPGRADE_SPEED_UP_DIALOG_TEXT = "ランクアップをすぐに完了します<br>あと <0>";

	public static readonly int[] GRASS_SUBSTITUTE_RATES;

	public static readonly int[] WOOD_SUBSTITUTE_RATES;

	public static readonly int[] FOOD_SUBSTITUTE_RATES;

	public static readonly int[] IRON_SUBSTITUTE_RATES;

	public static readonly int[] MAGIC_STONE_SUBSTITUTE_RATES;

	public static readonly int[] STAMINA_SUBSTITUTE_RATES;

	public static readonly int[] GOLD_COIN_SUBSTITUTE_RATES;

	public static readonly int[] SILVER_COIN_SUBSTITUTE_RATES;

	public static readonly int[] COPPER_COIN_SUBSTITUTE_RATES;

	public const string BELONG_TOWN_SELECT_EXPLAIN = "ﾚﾍﾞﾙｱｯﾌﾟなどの際に所属した街から<br>費用が引かれます。<br>ﾚﾍﾞﾙ上限は所属ﾀｳﾝﾎｰﾙから算出されます。";

	public static readonly string[] DEFAULT_KING_NAME;

	public const int MAX_KING_NAME_LENGTH = 14;

	public const int GACHA_JOB_ONE_TIME_COST = 400;

	public const int GACHA_JOB_TEN_TIMES_COST = 4000;

	public const int GACHA_CHIP_ONE_TIME_COST = 50;

	public const int GACHA_CHIP_TEN_TIMES_COST = 500;

	public const int GACHA_ITEM_ONE_TIME_COST = 10;

	public const int GACHA_ITEM_TEN_TIMES_COST = 100;

	public const int GACHA_EQUIP_ONE_TIME_COST = 150;

	public const int GACHA_EQUIP_TEN_TIMES_COST = 1500;

	public const int GACHA_FRIEND_ONE_TIME_COST = 1;

	public const int GACHA_FRIEND_TEN_TIMES_COST = 10;

	public const int GACHA_TICKET_COST = 1;

	public const int INITIAL_GACHA_JOB_TICKET = 0;

	public const int INITIAL_GACHA_EQUIP_TICKET = 0;

	public const int INITIAL_GACHA_CHIP_TICKET = 0;

	public const int INITIAL_GACHA_ITEM_TICKET = 0;

	public const int WILD_ANIMAL_STAY_TIME_SECONDS = 360;

	public const int MAX_CRAFT_HOURS_IN_ONE_DAY = 4;

	public const int REQUIRED_MATERIALS_NUM_IN_ONE_DAY = 1;

	public const int TIRED_WALK_HP_RATE_THRESHOLD = 20;

	public const int LOW_MP_RATE_THRESHOLD = 20;

	public const int LOW_ENERGY_RATE_THRESHOLD = 10;

	public const int MAX_TENT_ENERGY_RECOVERY_RATE = 75;

	public const int EVAL_PRODUCT_TIME_FRAMES = 60;

	public const int REGI_BILLING_TIME_FRAMES = 40;

	public const int CLERK_STAND_BEHIND_REGI_TIME_SECONDS = 5;

	public const int MAX_EXPLORATION_TIME_SECONDS = 500;

	public static readonly int[] RESEARCH_SKIP_COST_RATE;

	public const int JOB_KING = 0;

	public const int JOB_CITIZEN = 1;

	public const int JOB_FARMER = 2;

	public const int JOB_CARPENTER = 3;

	public const int JOB_CARRIER = 4;

	public const int JOB_MERCHANT = 5;

	public const int JOB_PROFESSOR = 6;

	public const int JOB_COOK = 7;

	public const int JOB_CRAFTSMAN = 8;

	public const int JOB_BLACKSMITH = 9;

	public const int JOB_DOCTOR = 10;

	public const int JOB_PRIEST = 11;

	public const int JOB_DAIRYMAN = 12;

	public const int JOB_GUARD = 13;

	public const int JOB_KNIGHT = 14;

	public const int JOB_MAGICIAN = 15;

	public const int JOB_HEAVY_KNIGHT = 16;

	public const int JOB_GUNNER = 17;

	public const int JOB_ARCHER = 18;

	public const int JOB_NINJA = 19;

	public const int JOB_SAMURAI = 20;

	public const int JOB_VIKING = 21;

	public const int JOB_PIRATE = 22;

	public const int JOB_HERO = 23;

	public const int JOB_WIZARD = 24;

	public const int JOB_OLD_PRIEST = 25;

	public const int JOB_SANTA_CLAUS = 26;

	public const int JOB_COMMANDO = 27;

	public const int JOB_DRAGOON = 28;

	public const int JOB_BERSERKER = 29;

	public const int JOB_ARTIST = 30;

	public const int JOB_ACROBAT = 31;

	public const int JOB_BEASTMASTER = 32;

	public const int INIT_MAX_DUNGEON_CONQUEST_MEMBERS_NUM = 2;

	public const int INIT_MAX_BOSS_BATTLE_MEMBERS_NUM = 2;

	public static readonly string[] BUILD_TAB_NAMES;

	public static readonly int[] TOWN_RANK_UP_SKIP_COST_RATE;

	public const int MAX_AGILITY = 99999;

	public const int MAX_ATTACK_COUNT_PER_SECOND = 20;

	public const int MIN_LIMIT_HIT_RATE = 5;

	public const int MAX_LIMIT_HIT_RATE = 97;

	public const int MIN_LIMIT_EVADE_RATE = 0;

	public const int MAX_LIMIT_EVADE_RATE = 99;

	public const string DESTRUCT_COMMAND_EXPLAIN = "施設を撤去します";

	public const string REPLACE_COMMAND_EXPLAIN = "施設を入れ替えます";

	public static readonly int[] STAMINA_RECOVER_COST_RATE;

	public static readonly int[] REBIRTH_SKIP_COST_RATE;

	public const string TAPJOY_MOVIE_AD_DIALOG_TEXT = "動画を最後まで見ると<br>ダイヤがもらえるよ!";

	public const string SCREENSHOT_SHARE_TEXT = "冒険キングダム島で王国を作っているよ。一緒に冒険しよう。<br>#カイロソフト<br>";

	public const string SCREENSHOT_DRAW_TEXT = "王国を撮影して<br>SNSでシェアしよう";

	public const int DEFAULT_MAX_TOWN_RANK = 30;

	public const int DROP_LIFE_TIME_SECOND = 600;

	public const int FRIEND_STAY_TIME = 900;

	public const int FRIEND_THANK_BONUS_BORDER = 5;

	public const string BOSS_BATTLE_GIVE_UP_DIALOG_TEXT = "戦闘を取りやめて撤退します<br>※宝箱は獲得できません";

	public static readonly int[] BATTLE_SCORE_RANKING_BORDER;

	public const string BATTLE_SCORE_RANKING_EXPLAIN = "ﾊﾞﾄﾙﾎﾟｲﾝﾄを1日1回登録して<br>ﾗﾝｷﾝｸﾞ上位を目指そう!<br>ﾓﾝｽﾀｰを倒すとﾎﾟｲﾝﾄが貯まるよ!<br>※結果発表は、翌日になります。";

	public const string BATTLE_SCORE_RANKING_EXPLAIN_2 = "ﾀﾞﾒｰｼﾞを与えるとﾎﾟｲﾝﾄUP<br>ﾀﾞﾒｰｼﾞを受けるとﾎﾟｲﾝﾄDown<br>うまく戦って高得点を目指そう<br>翌日に報酬をもらってね";

	public const int CURRENT_CONSTRUCTION_MAX_BASE = 4;

	public const int REVIVAL_ADD_VAULE = 3;

	public static readonly int[] MONSTER_TO_FACILITY_DAMAGES;

	public const int FACILITY_TO_MONSTER_DAMAGE_RATE = 15;

	public const int FACILITY_TO_MONSTER_HIT_RATE = 80;

	public const int DISPATCH_COST_RATE_OF_DISTANCE = 15;

	public const int FIRST_DEFEAT_BONUS = 2;

	public static readonly int[] EQUIP_LOCK_LEVEL;

	public static readonly int[] EQUIP_LOCK_COND_VALUE;

	public static readonly int[] EQUIP_LOCK_COIN_OPEN;

	public static readonly int[] EQUIP_LOCK_LEVEL_UNDER_RANK_C;

	public static readonly int[] EQUIP_LOCK_COND_VALUE_UNDER_RANK_C;

	public static readonly int[] EQUIP_LOCK_COIN_OPEN_UNDER_RANK_C;

	public const int EQUIP_EXP_CORRECT = 60;

	public const int EQUIP_EXP_AFFINITY_BONUS = 150;

	public const int BOSS_BATTLE_MAX_RETRY_TIMES = 3;

	public const int BOSS_BATTLE_RETRY_COST = 100;

	public static readonly int[] BOSS_BATTLE_RETRY_COSTS;

	public const string BOSS_BATTLE_RETRY_DIALOG_TEXT = "全員復活して途中から<br>再挑戦しますか<br><pic=money><0>";

	public const string CAMPAIGN_UNDER_TEXT = "ﾌﾚﾝﾄﾞと討伐数をｼｪｱできます。<br>全ﾓﾝｽﾀｰを倒して賞品をもらおう";

	public const string ITEM_ADD_TO_TOWN_SELECT_EXPLAIN = "取得したアイテムを与える街を選んで下さい。<br>アイテム倉庫にしまわれます。<br>溢れた分は受け取れないので注意してください。";

	public const string DLG_RESEARCH_CANCEL_TEXT = "担当を取り消しますか<br>※溜めたポイントはなくなります";

	public const string DLG_RESEARCH_REMOVE_TEXT = "担当中の研究がリセットされます。<br>よろしいですか";

	public const int ENEMY_APPEAR_RATE_WHEN_GATHERING = 15;

	public const int MAX_STANDING_SLEEP_ENERGY_RECOVERY_RATE = 50;

	public const string DUNGEON_VICTORY_POPUP_TEXT = "<0>さん  洞窟撃破!";

	public const string DUNGEON_LOSE_POPUP_TEXT = "<0>さん  洞窟で敗北…";

	public const int ENEMY_APPEAR_RATE_WHEN_DISPEL_CLOUD = 30;

	public const string NOT_ENOUGH_SHOP_ITEM_PRODUCT_ID = "dia_1000_case0";

	public const int HISCORE_PEACE_RATE = 50;

	public const int HISCORE_MONSTER_DEFEAT_RATE = 1;

	public const int HISCORE_MATERIAL_POINT_RATE = 3;

	public const int HISCORE_RESIDENT_PARAM_RATE = 1;

	public const int HISCORE_KINGDOM_RANK_RATE = 30;

	public const int HISCORE_RESIDENT_NUM_RATE = 10;

	public const int HISCORE_EQUIP_FOUND_RATE = 10;

	public const int HISCORE_ITEM_FOUND_RATE = 10;

	public const int HISCORE_FURNITURE_FOUND_RATE = 10;

	public const int HORSE_SPEED_RATE = 250;

	public const int DASH_SPEED_RATE = 200;

	public const string FRIEND_CALL_EMPTY_TEXT = "他のプレイヤーとフレンドに<br>なると討伐で協力してもらえるよ<br>「ﾌﾚﾝﾄﾞ郵便局」に行ってみよう!";

	public const int COPPER_COIN_RATE_SILVER = 25;

	public const int SILVER_COIN_RATE_GOLD = 25;

	public const int JOB_SHOP_F_RANK_PRICE = 100;

	public const int JOB_SHOP_E_RANK_PRICE = 200;

	public const int JOB_SHOP_D_RANK_PRICE = 100;

	public const int JOB_SHOP_C_RANK_PRICE = 500;

	public const int JOB_SHOP_B_RANK_PRICE = 1000;

	public const int JOB_SHOP_A_RANK_PRICE = 2000;

	public const int JOB_SHOP_S_RANK_PRICE = 99999;

	public static readonly int[] JOB_SHOP_RANK_PRICE;

	public static readonly int[] TRIAL_FRIEND_PERSONS;

	public static readonly int[] TRIAL_FRIEND_COST;

	public const int MAX_ATTACK_DISTANCE_TO_TOWN = 125;

	public static readonly int[] POTENTIAL_EXP_VALUE;

	public const int POTENTIAL_UP_LEVEL_LIMIT = 30;

	public const int DEFAULT_POTENTIAL_VALUE = 5;

	public const int CAMERA_SCROLL_FRAME_ADD_LENGTH = 30;

	public const int HIGHSPEED_MODE_RECOVERY_COST_PER_MINUTE = 1;

	public const int HIGHSPEED_MODE_REDZONE_RATE = 1;

	public const int HIGHSPEED_MODE_SECONDS_PER_ONE_PERCENT = 20;

	public const int RATE_OF_WANDERER_APPEAR_FROM_SHIP = 12;

	public const int PVP_BATTLE_CHANGE_COST = 80;

	public const int PVP_BATTLE_START_COST_SELECT = 8;

	public const int PVP_BATTLE_START_COST_RANDOM = 4;

	public const int PVP_BATTLE_JOIN_MAX_DEFAULT = 2;

	public const int PVP_BATTLE_DEFFENCE_WIN_POINT = 2;

	public const int PVP_BATTLE_REVENGE_RATE = 200;

	public const string PVP_BATTLE_RANDOM_KICK = "対戦をお断りします。<br>よろしいですか。";

	public const int WOUNDED_TIME_OUT_SECONDS = 120;

	public const int WOUNDED_COMEBACK_TIME_SECONDS = 25;

	public static readonly int[] VISITOR_APPEAR_INTERVAL_SECONDS;

	public const int UNFOUND_CRAFT_TIME_RATE = 200;

	public const int MASTER_HUMAN_MAX_DEFAULT = 8;

	public const int MASTER_HUMAN_INHERIT_COUNT = 3;

	public const int INHERIT_LIMIT_COUNT = 1;

	public const int INHERIT_EXP_BONUS_VALUE = 70;

	public const int INHERIT_JOB_BONUS_VALUE = 30;

	public const string INHERIT_EXPLAIN = "経験値を<0>%受け継ぎます。<br>同じ職業だと<1>%ボーナス";

	public const string INHERIT_MASTER_EXPLAIN = "能力と経験値を他の住民に渡します。<br>設定すると街に戻せなくなります。";

	public const string INHERIT_MASTER_DIALOG = "師匠に設定します。<br>※街に戻せなくなります。";

	public const int INHERIT_COND_LEVEL = 5;

	public const int ATTRIBUTE_MATCH_ATTACK_RATE = 150;

	public const int AURA_ENEMY_APPEAR_DEFEAT_COUNT_INTERVAL = 30;

	public static readonly int[] BORN_RATES;

	public static readonly int[] BORN_POSSIBILITY_THRESHOLDS;

	public static readonly string[] BORN_POSSIBILITY_TEXT;

	public const int MAX_EGG_ITEM_CHARGE_NUM_FACTOR = 10;

	public const int EGG_PARAMETER_MAX = 5000;

	public const int MONSTER_RECOVER_COST_RATE = 150;

	public const int MONSTER_FARM_MAX = 40;

	public const string MONSTER_FARM_REMOVE_TEXT = "<0>は<br>荒野に去っていきました";

	public const int COIN_SALE_BEGINNER_LIMIT_TIME_SECONDS = 28800;

	public const string BONUS_BUTTON_BEGINNER_SALE_TEXT = "お得ﾀﾞｲﾔ";

	public const string BONUS_BUTTON_FIRST_OF_MONTH_SALE_TEXT = "お得ﾀﾞｲﾔ";

	public const string BONUS_BUTTON_LOGIN_EVERY_5_DAYS_SALE_TEXT = "お得ﾀﾞｲﾔ";

	public const int COIN_SALE_BEGINNER_DISP_PRICE_ANDROID = 100;

	public const int COIN_SALE_FIRST_OF_MONTH_DISP_PRICE_ANDROID = 500;

	public const int COIN_SALE_LOGIN_EVERY_5_DAYS_DISP_PRICE_ANDROID = 600;

	public const int DAIYA_FIRST_MONTH_DISP_PRICE_IOS = 500;

	public const int DAIYA_BEGINNER_CAMPAIGN_DISP_PRICE_IOS = 100;

	public const int DAIYA_FIVE_DAY_DISP_PRICE_IOS = 600;

	public const string RANK_UP_MATERIAL_EXPLAIN = "資源やアイテムは派遣と<br>討伐を繰り返すと入手できます";

	public const int MAX_MONSTER_LEVEL = 5000;

	public const string ADVENTURER_RETURN_POPUP_TEXT = "冒険者 <0>さん 滞在を終え帰国";

	public const string ADVENTURER_DOWN_POPUP_TEXT = "冒険者 <0>さん 力尽きました…";

	public const int ADVENTURER_STAYING_DAYS = 10;

	public const int MONSTER_SHOP_LEVEL_UP_ITEM = 9;

	public const int MONSTER_SHOP_RANK_UP_ITEM = 10;

	public const int MONSTER_SHOP_LEVEL_UP_COST = 1;

	public const int MONSTER_SHOP_RANK_UP_COST = 1;

	public const int MONSTER_SHOP_MAX_LEVEL = 99;

	public const int MONSTER_SHOP_MAX_RANK = 50;

	public const int MONSTER_MIX_COST_ITEM = 70;

	public const int MONSTER_MIX_ITEM_COST = 1;

	public const string HIGHSPEED_MODE_RECOVERY_TEXT = "<pic=money><0>を使用して<br>ゲージを回復しますか?";

	public static readonly string[] GUERRILLA_DUNGEON_DIFFICULTY;

	public static readonly string[] GUERRILLA_DUNGEON_REAWRD;

	public static readonly int[] GUERRILLA_KAIRO_ROOM_COST_PER;

	public static readonly int[] GUERRILLA_WAIRO_DUNGEON_COST_PER;

	public static readonly string[] SHOP_CONTENT_NAME;

	public const string GUERRILLA_WAIRO_DUNGEON_APPEAR_POPUP_TEXT = "ワイロダンジョンが出現しました";

	public const string GUERRILLA_WAIRO_DUNGEON_DISAPPEAR_POPUP_TEXT = "ワイロダンジョンが消滅しました";

	public const int ENDLESS_DUNGEON_LV_MAX_DEPTH = 9999;

	public const int SLOT_ADD_LOGIN_COUNT = 3;

	public const string MONSTER_GET_EXP_TEXT = "参加モンスターが経験値 <0> GET!";

	public const int REVIEW_BONUS_START_RANK = 10;

	public const int RESIDENT_SPEED_UP_RATE = 200;

	public const int ARENA_AREA_NUMBER = 20;

	public const string DISPATCH_CANCEL_CONFIRM_TEXT = "派遣をキャンセルしますか?";

	public const string GUERRILLA_SHARE_TEXT = "冒険キングダム島で今!<br>ワイロダンジョンが出現中だよ!<br>急げ!<br>#カイロソフト<br>";

	public const string GUERRILLA_SHARE_DIALOG_TEXT = "スクリーンショットのシェアで<br>1度だけ<pic=stamina>が回復します。<br>お友達に拡散しよう";

	public const int SKILL_CONTINUITY_ATTACK_INTERVAL = 5;

	public const int MAX_SKILL_SLOT = 9;

	public static readonly int[] SKILL_INVOCATION_RATES;

	public static readonly string[] SKILL_INVOCATION_LEVEL_STRS;

	public static readonly int[] SKILL_RECOVERY_INVOCATION_RATES;

	public static readonly int[] SKILL_RESURRECTION_INVOCATION_RATES;

	public const int MAX_INVOKING_SKILL_USE_COUNT = 10;

	public const int BOSS_BATTLE_BONUS_CHANCE_RATE = 20;

	public const int EXTRA_RAISING_RATE_WHEN_BOSS_BATTLE_NO_BONUS_CHANCE = 5;

	public const int BOSS_BATTLE_BONUS_CHANCE_TREASURE_DROP_RATE = 50;

	public static readonly string[] BOSS_BATTLE_BONUS_CHANCE_NAMES;

	public const int TOWN_AREA_EXPANSION_RANK_INTERVAL = 10;

	public const int TOWN_AREA_EXPANSION_NUM = 2;

	public const int TELEPORT_MIN_DISTANCE = 35;

	public const int SKILL_AUTO_RECOVERY_INTERVAL_SECONDS = 5;

	public const string INTO_MONSTER_FARM_CONFIRM_TEXT = "<0> を<br>モンスター牧場へ入れますか?";

	public const int FACILITY_MAX_LEVEL = 100;

	public const int MONSTER_GAIN_EXP_DIVIDE_VALUE = 2;

	public const int GATHERING_EXP_RATE = 15;

	public const int CLOUD_DISPEL_EXP_RATE = 10;

	public const int CRAFT_TIME_RATE_WHEN_NO_CRAFT_SKILL = 200;

	public static readonly int[] RESTORING_WASTELAND_NEEDED_DAMAGES;

	public const int RESTORING_WASTELAND_DAMAGE_RATE_WHEN_EQUIPPED_FARM_SKILL = 200;

	public const int MAX_DISTANCE_TO_GO_TO_GATHERING = 90;

	public const int TOWN_RANK_INTERVAL_OF_KING_RANK_UP = 15;

	public const int MONSTER_EXP_RATE = 30;

	public const int FACILITY_EFFECT_RANGE_RADIUS = 3;

	public const int RELOCATION_SHOP_MAX_CAPACITY = 8;

	public const string RELOCATION_EXPLAIN = "設定すると他の街で呼ぶまで<br>街からいなくなります";

	public const string RELOCATOR_DETAIL_EXPLAIN = "呼び出すには空きのある<br>タウンホールを選択してください";

	public const int CRAFT_SUCCESS_RATE = 45;

	public const int PVP_GENERATE_INTERVAL_MINUTE = 10;

	public static readonly int[] EQUIP_EXPS_GET_IN_SHOPPING;

	public const int FRIEND_CONQUEST_COOL_DOWN_TIME_MINUTE = 60;

	public const string CLOSE_AREA_DIALOG_TEXT = "このエリアのボスを塞ぎますか?<br>エリアは再び雲に覆われます。";

	public const int MIN_TIME_SHORTENING_SECOND = 20;

	public static readonly int[] CRITICAL_RATES_0_TO_99;

	public static readonly int[] CRITICAL_RATES_100_TO_999;

	public static readonly int[] CRITICAL_RATES_1000_TO_99999;

	public const string EQUIP_EXCHANGE_POPUP_TEXT = "色んな装備を集めて交換してね";

	public const string JOB_SHOP_POPUP_TEXT = "曜日によって職業が変わります。";

	public const int JOB_SHOP_RESTOCK_NUM = 3;

	public const string REPELLED_ENEMY_ATTACK_POPUP_TEXT = "襲撃が収まりました。";

	public const int PORT_BELONG_TOWN_SETTING_DIA_COST = 20;

	public static readonly int[] WATER_MAPCHIP_DATA_IDS;

	public static readonly int[] MONSTER_SKILL_ADDITIONAL_ITEM_NUMS;

	public const string MONSTER_SKILL_EXPLAIN = "ﾗﾝｸで技装備枠が増加します";

	public const int ENEMY_GENERATOR_GENERATION_NUM = 3;

	public const int ENEMY_GENERATOR_MAX_GENERATION_NUM_IN_ONE_DAY = 12;

	public const int ENEMY_GENERATOR_LOCK_DAY_COUNT = 12;

	public const int ENEMY_GENERATOR_DIA_COST_OF_DESTRUCT_WITH_STOCK = 50;

	public const int INFINITE_SURVEY_MAX_COUNT = 100;

	public static readonly string[] SURVEY_SUCCESS_COMMENTS;

	public static readonly string[] SURVEY_FAILURE_COMMENTS;

	public const int SURVEY_REGRETTABLY_FAILURE_THRESHOLD_OF_SUCCESS_RATE = 70;

	public static readonly int[] SURVEY_SKIP_COST_RATE;

	public const string VERSION_UP_APP_DIALOG_TEXT = "ｱﾌﾟﾘの更新が必要です<br>ｱﾝｲﾝｽﾄｰﾙしないで下さい";

	public static readonly string[] COLLECTION_LIST_EXPLAIN_TEXTS;

	public const int RELOCATION_SHOP_ADDITIONAL_NUM_PER_EXPANSION = 8;

	public const int RELOCATION_SHOP_MAX_NUM_OF_EXPANSION = 9;

	public const int RELOCATION_SHOP_EXPANSION_DIA_COST = 300;

	public const string RELOCATION_SHOP_EXPANSION_CONFIRM_DIALOG_TEXT = "枠を <0> 個追加しますか<br><pic=money><1>";

	public const string RELOCATION_SHOP_EXPANDED_MESSAGE_BOX_TEXT = "枠を <0> 個追加しました<br>現在 最大 <1>";

	public const int MONSTER_FARM_ADDITIONAL_NUM_PER_EXPANSION = 10;

	public const int MONSTER_FARM_MAX_NUM_OF_EXPANSION = 5;

	public const int MONSTER_FARM_EXPANSION_DIA_COST = 150;

	public const string MONSTER_FARM_EXPANSION_CONFIRM_DIALOG_TEXT = "枠を <0> 個追加しますか<br><pic=money><1>";

	public const string MONSTER_FARM_EXPANDED_MESSAGE_BOX_TEXT = "枠を <0> 個追加しました<br>現在 最大 <1>";

	public const int MAX_MONSTER_RANK = 500;

	public const int CHURCH_DATA_ID = 242;

	public const int MARRIAGE_BASE_DIA_COST = 5;

	public const int MARRIAGE_EXTRA_DIA_COST_PER_1_PERCENT = 20;

	public static readonly int[] CHILD_GROWTH_REQUIRED_TIMES;

	public static readonly int[] CHILD_GROWTH_SKIP_COST_RATE;

	public const string ASSIGN_HUMAN_GEN2_TO_TOWN_EXPLAIN = "大人になった第二世代の民<br>保育所には戻せなくなります。";

	public const int ANIMAL_WATCH_COUNT_LIMIT = 25;

	public const int EXHIBITION_SHELF_PRICE_THAT_EXCEEDED_WATCH_COUNT_LIMIT = 5;

	public const int MIN_TURN_NUM_OF_SKILL_THAT_AFFECTS_OPPONENT = 2;

	public const int MAX_TURN_NUM_OF_SKILL_THAT_AFFECTS_OPPONENT = 5;

	public const int MIN_HIT_RATE_OF_SKILL_THAT_AFFECTS_OPPONENT = 25;

	public const int MAX_HIT_RATE_OF_SKILL_THAT_AFFECTS_OPPONENT = 55;

	public const int MIN_EVASION_RATE_OF_SKILL_THAT_AFFECTS_OPPONENT = 5;

	public const int MAX_EVASION_RATE_OF_SKILL_THAT_AFFECTS_OPPONENT = 20;

	public static readonly int[] DATE_SKIP_COST_RATE;

	public static readonly int[] DATE_FRIENDLY_RISING_VALUES;

	public static readonly int[] DATE_BIG_SUCCESS_RATES;

	public static readonly string[] DATE_RESULT_TEXTS;

	public const string DATE_SUCCESS_TEXT = "さらに<0>%UP!";

	public static readonly int[] DATE_ADDITIONAL_FRIENDLY_RATE_ON_FAILURE;

	public static readonly int[] DATE_ADDITIONAL_FRIENDLY_RATE_ON_NORMAL;

	public static readonly int[] DATE_ADDITIONAL_FRIENDLY_RATE_ON_SUCCESS;

	public static readonly int[] DATE_ADDITIONAL_FRIENDLY_RATE_ON_MEDIUM_SUCCESS;

	public static readonly int[] DATE_ADDITIONAL_FRIENDLY_RATE_ON_BIG_SUCCESS;

	public const int GATHERING_PARAM_VALUE_OF_COLLECTION_MAX_SUCCESS_RATE = 999;

	public static readonly int[] COLLECTION_SUCCESS_RATE;

	public const int CHAOS_STONE_DATA_ID = 221;

	public const int MAX_BATTLE_RANK = 100;
}
