using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Localization.Settings;
using static JJH_Constants;

public class CommonDataLoader : MonoBehaviour
{
    public static CommonDataLoader Instance { get; private set; }

    private Dictionary<string, CommonStringData> MainStringData;
    private Dictionary<string, CommonStringData> TooltipStringData;
    private Dictionary<string, CommonStringData> SystemStringData;
    private Dictionary<string, CommonStringData> IngameStringData;

    public List<CommonStringData> MainStringDataList;
    public List<CommonStringData> TooltipStringDataList;
    public List<CommonStringData> SystemStringDataList;
    public List<CommonStringData> IngameStringDataList;

    public static event Action OnReloaded;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);

        MainStringData = new();
        MainStringDataList = new();
        TooltipStringData = new();
        TooltipStringDataList = new();
        SystemStringData = new();
        SystemStringDataList = new();
        IngameStringData = new();
        IngameStringDataList = new();

        ResourceLoad();
    }

    private void OnEnable() => LanguageSettings.OnChanged += ReloadLocalizationData;
    private void OnDisable() => LanguageSettings.OnChanged -= ReloadLocalizationData;

    private async UniTaskVoid Start()
    {
        await LocalizationSettings.InitializationOperation.Task;
        LanguageSettings.ApplyUnityLocale();
    }

    public void ResourceLoad()
    {
        string mainData = "", tooltipData = "", systemData = "", ingameData ="";

        string nowCont = LanguageSettings.Code;

        try
        {
            mainData = Resources.Load<TextAsset>($"{COMMON_STRING_ASSET_DATA_PATH}{MAIN_COMMON_DATA}_{TEXT}_{nowCont}").text;
            tooltipData = Resources.Load<TextAsset>($"{COMMON_STRING_ASSET_DATA_PATH}{TOOLTIP_COMMON_DATA}_{TEXT}_{nowCont}").text;
            systemData = Resources.Load<TextAsset>($"{COMMON_STRING_ASSET_DATA_PATH}{SYSTEM_COMMON_DATA}_{TEXT}_{nowCont}").text;
            ingameData = Resources.Load<TextAsset>($"{COMMON_STRING_ASSET_DATA_PATH}{INGAME_COMMON_DATA}_{TEXT}_{nowCont}").text;
        }
        catch (Exception e)
        {
            Debug.LogError($"[DataLoad] 범용 데이터 로드 실패 : {e.Message}");
        }

        try
        {
            // 리스트 변환
            MainStringDataList = JsonConvert.DeserializeObject<List<CommonStringData>>(mainData);
            TooltipStringDataList = JsonConvert.DeserializeObject<List<CommonStringData>>(tooltipData);
            SystemStringDataList = JsonConvert.DeserializeObject<List<CommonStringData>>(systemData);
            IngameStringDataList = JsonConvert.DeserializeObject<List<CommonStringData>>(ingameData);

            // 딕셔너리 가공
            MainStringData = MainStringDataList?.ToDictionary(x => x.Id) ?? new Dictionary<string, CommonStringData>();
            TooltipStringData = TooltipStringDataList?.ToDictionary(x => x.Id) ?? new Dictionary<string, CommonStringData>();
            SystemStringData = SystemStringDataList?.ToDictionary(x => x.Id) ?? new Dictionary<string, CommonStringData>();
            IngameStringData = IngameStringDataList?.ToDictionary(x => x.Id) ?? new Dictionary<string, CommonStringData>();
        }
        catch (JsonException jsonEx)
        {
            // JSON 문법(쉼표 누락, 중괄호 미닫힘 등) 오류 발생 시
            Debug.LogError($"[JSON Parsing] JSON 데이터 파싱 중 문법 오류 발생: {jsonEx.Message}");
        }
        catch (Exception e)
        {
            // 이외 런타임 에러
            Debug.LogError($"[DataProcessing] 데이터 변환 및 딕셔너리 구성 중 오류 발생: {e.Message}");
        }
    }

    public void ReloadLocalizationData()
    {
        Debug.Log("[DataLoad] 언어 설정 변경에 따른 리소스 리로드");
        ResourceLoad();
        OnReloaded?.Invoke();
    }

    /// <summary>
    /// 메인 데이터 호출
    /// </summary>
    /// <param name="id">호출하는 데이터 string</param>
    /// <returns>호출된 데이터 Desc</returns>
    public string LoadMainData(string id)
    {
        if (MainStringData.TryGetValue(id, out CommonStringData data))
            return data.Description;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return "";
        }
    }

    /// <summary>
    /// 툴팁 데이터 호출
    /// </summary>
    /// <param name="id">호출하는 데이터 string</param>
    /// <returns>호출된 데이터 Desc</returns>
    public string LoadTooltipData(string id)
    {
        if (TooltipStringData.TryGetValue(id, out CommonStringData data))
            return data.Description;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return "";
        }
    }

    /// <summary>
    /// 시스템 데이터 호출
    /// </summary>
    /// <param name="id">호출하는 데이터 string</param>
    /// <returns>호출된 데이터 Desc</returns>
    public string LoadSystemData(string id)
    {
        if (SystemStringData.TryGetValue(id, out CommonStringData data))
            return data.Description;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return "";
        }
    }

    /// <summary>
    /// 인게임 데이터 호출
    /// </summary>
    /// <param name="id">호출하는 데이터 string</param>
    /// <returns>호출된 데이터 Desc</returns>
    public string LoadIngameData(string id)
    {
        if (IngameStringData.TryGetValue(id, out CommonStringData data))
            return data.Description;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return "";
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
