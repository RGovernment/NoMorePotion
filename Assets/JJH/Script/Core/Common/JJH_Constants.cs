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

    // 메인(로비) 텍스트 호출 상수
    public const string MAIN_DAY_COUNT = "DayCount";
    public const string MAIN_DAY_COUNT_SHORT = "DayCountShort";
    public const string MAIN_EMPTY_SAVE_SLOT = "EmptySaveSlot";
    public const string MAIN_NICK_NAME_BLANK = "NickNameBlank";
    public const string MAIN_NICK_NAME_WARNING_LENG = "NickNameWarningLeng";
    public const string MAIN_QUICK_GAME_TEXT = "QuickGameText";
    public const string MAIN_RANK_CONNECT = "RankConnect";
    public const string MAIN_RANK_CONNECT_FAIL = "RankConnectFail";
    public const string MAIN_READY_MENT = "ReadyMent";
    public const string MAIN_ROOM_BEHIND = "RoomBehind";
    public const string MAIN_ROOM_CODE_JOIN_FAIL = "RoomCodeJoinFail";
    public const string MAIN_ROOM_COUNT_DROP_DOWN = "RoomCountDropDown";
    public const string MAIN_ROOM_CREATE_FAIL = "RoomCreateFail";
    public const string MAIN_ROOM_JOIN_FAIL = "RoomJoinFail";
    public const string MAIN_ROOM_JOIN_FAIL_FULL = "RoomJoinFailFull";
    public const string MAIN_ROOM_JOIN_FAIL_NOT_FOUND = "RoomJoinFailNotFound";
    public const string MAIN_ROOM_JOIN_FAIL_START = "RoomJoinFailStart";
    public const string MAIN_ROOM_QUICK_MATCH_FAIL = "RoomQuickMatchFail";
    public const string MAIN_SAVE_BOSS_TEXT = "SaveBossText";
    public const string MAIN_SAVE_CHECK = "SaveCheck";
    public const string MAIN_SAVE_PLAY_TIME = "SavePlayTime";
    public const string MAIN_SAVE_SLOT = "SaveSlot";
    public const string MAIN_SAVE_TIME = "SaveTime";
    public const string MAIN_TUTORIAL_1 = "Tutorial1";
    public const string MAIN_TUTORIAL_2 = "Tutorial2";

    // 인게임 텍스트 호출 상수
    public const string INGAME_ACTIVE_TUTORIAL = "ActiveTutorial";
    public const string INGAME_AUTO_SAVED = "AutoSaved";
    public const string INGAME_COMBINE_BUTTON = "CombineButton";
    public const string INGAME_COMPOSIT_BUTTON = "CompositButton";
    public const string INGAME_CONFIRM_LEAVE_TO_LOBBY = "ConfirmLeaveToLobby";
    public const string INGAME_CONFIRM_LEAVE_UNSAVED = "ConfirmLeaveUnsaved";
    public const string INGAME_CONFIRM_QUIT_TO_TITLE = "ConfirmQuitToTitle";
    public const string INGAME_CONFIRM_TO_TITLE = "ConfirmToTitle";
    public const string INGAME_COPIED = "Copied";
    public const string INGAME_CRAFT_FAILED = "CraftFailed";
    public const string INGAME_CRAFT_FAIL_NOT_ENOUGH = "CraftFailNotEnough";
    public const string INGAME_CRAFT_MIXED = "CraftMixed";
    public const string INGAME_CRAFT_NOT_ENOUGH = "CraftNotEnough";
    public const string INGAME_CRAFT_NO_RECIPE = "CraftNoRecipe";
    public const string INGAME_CRAFT_POTION_NO_SALVAGE = "CraftPotionNoSalvage";
    public const string INGAME_CRAFT_POWDER_NO_SALVAGE = "CraftPowderNoSalvage";
    public const string INGAME_DAY_FORMAT = "DayFormat";
    public const string INGAME_EXIT_GAME_TEXT = "ExitGameText";
    public const string INGAME_NICK_NAME_LIMIT = "NickNameLimit";
    public const string INGAME_READY = "Ready";
    public const string INGAME_READY_CANCEL = "ReadyCancel";
    public const string INGAME_RESULT_CLEAR = "ResultClear";
    public const string INGAME_RESULT_DEFEAT = "ResultDefeat";
    public const string INGAME_SALVAGE_NOT_ENOUGH = "SalvageNotEnough";
    public const string INGAME_SALVAGE_ONLY_MATERIAL = "SalvageOnlyMaterial";
    public const string INGAME_SAVE_BLOCKED_AT_NIGHT_STATE = "SaveBlockedAtNightState";
    public const string INGAME_SAVE_COMPLATE_STATE = "SaveComplateState";
    public const string INGAME_SAVE_FAIL_STATE = "SaveFailState";
    public const string INGAME_SAVE_STATE_UNKNOWN = "SaveStateUnknown";
    public const string INGAME_SOMEONE = "Someone";
    public const string INGAME_TEAM_INVENTORY_FULL = "TeamInventoryFull";
    public const string INGAME_TIME_SECONDS = "TimeSeconds";
    public const string INGAME_UNTIL_DAY = "UntilDay";
    public const string INGAME_UNTIL_NIGHT = "UntilNight";
    public const string INGAME_VOTE_REQUEST = "VoteRequest";

    // 툴팁 텍스트 호출 상수
    public const string TOOLTIP_BREAKABLE = "Breakable";
    public const string TOOLTIP_DURATION_ATTACK = "DurationAttack";
    public const string TOOLTIP_INSTANCE = "Instance";
    public const string TOOLTIP_INSTANCE_VALUE = "InstanceValue";
    public const string TOOLTIP_MINERAL_GROUP = "MineralGroup";
    public const string TOOLTIP_NO_EFFECT = "NoEffect";
    public const string TOOLTIP_PLANT_GROUP = "PlantGroup";
    public const string TOOLTIP_POTION_FAIL = "PotionFail";
    public const string TOOLTIP_TIME_TEXT = "TimeText";
}
