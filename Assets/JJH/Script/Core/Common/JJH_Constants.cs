public static class JJH_Constants
{
    //애니메이션 관련 상수값
    public const string IS_WALK = "IsWalk";
    public const string IS_RUN = "IsRun";
    public const string IS_NORMAL = "IsNormalAttack";
    public const string IS_DEAD = "IsDead";

    public const string POUND = "Pound";
    public const string ANIMATOR_MOVE_SPEED = "MoveSpeed";

    public const string ENEMY_TAG = "Enemy";
    public const string PLAYER_TAG = "Player";
    public const string CORE_TAG = "Core";

    // 몬스터 데이터 경로
    public const string ASSET_DATA_PATH = "Monster/";
    public const string MONSTER_DATA = "EnemyData";
    public const string NORMAL_TEXT = "Normal";
    public const string BOSS_TEXT = "Boss";
    public const string TEXT = "Text";

    // 범용 데이터 경로
    public const string COMMON_STRING_ASSET_DATA_PATH = "Common/";
    public const string POTION_STRING_ASSET_DATA_PATH = "Potion/";
    public const string STATUS_STRING_ASSET_DATA_PATH = "StatusEffect/";
    public const string MATERIAL_STRING_ASSET_DATA_PATH = "Material/";
    public const string MAIN_COMMON_DATA = "MainCommon";
    public const string TOOLTIP_COMMON_DATA = "TooltipCommon";
    public const string SYSTEM_COMMON_DATA = "SystemCommon";
    public const string INGAME_COMMON_DATA = "IngameCommon";
    public const string POTION_DATA = "Potion";
    public const string STATUS_DATA = "StatusEffect";
    public const string TRAP_DATA = "Trap";
    

    public const string COUNTRY_KR = "KR";
    public const string COUNTRY_EN = "EN";


    // 보스 데이터 호출 상수
    public const string WOLF_SUB_DATA_NORMAL_WOLF_HP = "NormalWolfHP";

    //스포너 관련
    public const string SPAWNER_DAY = "day";
    public const string SPAWNER_WAVE_START_TIME = "waveStartTime";
    public const string SPAWNER_ORDER = "order";

    public const int TARGET_CHANGE_TICK = 150;
    public const int FSM_TIMER = 100;
    public const int MIL_SEC = 1000;

    // 인벤토리 관련
    public const int PUBLIC_INVENTORY_SIZE = 250;
    public const int MAX_INVENTORY_SIZE_X = 1760;
    public const int MIN_INVENTORY_SIZE_X = 1240;
    public const float INVEN_SLIDE_TIME = 0.15f;
    public const float COMMON_FADE_TIME = 0.1f;


    public const float MIL_SEC_F = 1000f;

    public const int NetNone = -1;

    public const string SKILL_TEXT = "Skill";
    // Animator Bool 이름 접두어 (Skill1 ~ Skill4)
    public const string SKILL_PARAM_PREFIX = "Skill";
    public const int MAX_SKILL_SLOT = 4;
    public const string COUNTERED = "Countered";

    // 로컬라이징 할 경우 그곳으로 이전
    public const string COMBINE_TEXT_KR = "조합";
    public const string COMPOSIT_TEXT_KR = "분해";

    // 범용 호출 상수
    public const string DESCRIPTION = "Description";
    public const string NUMBER = "Number";
    public const string TIME = "Time";
    public const string VALUE = "Value";
    public const string NAME = "Name";
    public const string MATERIAL = "Material";
}
