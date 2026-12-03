using Enzeun.SO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using static JJH_Constants;

public class ItemDataLoader : MonoBehaviour
{
    public static ItemDataLoader Instance { get; private set; }

    private Dictionary<int, PotionTextData> PotionData;
    private Dictionary<int, StatusTextData> StatusData;
    private Dictionary<int, MaterialTextData> MaterialData;
    private Dictionary<int, TrapTextData> TrapData;

    public List<PotionTextData> PotionDataList;
    public List<StatusTextData> StatusDataList;
    public List<MaterialTextData> MaterialDataList;
    public List<TrapTextData> TrapDataList;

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

        PotionData = new();
        PotionDataList = new();
        StatusData = new();
        StatusDataList = new();
        MaterialData = new();
        MaterialDataList = new();
        TrapData = new();
        TrapDataList = new();
        ResourceLoad();
    }

    private void OnEnable() => LanguageSettings.OnChanged += ReloadLocalizationData;
    private void OnDisable() => LanguageSettings.OnChanged -= ReloadLocalizationData;

    public void ResourceLoad()
    {
        string potionData = "", statusData = "", materialData = "", trapData ="";

        string nowCont = LanguageSettings.Code;

        try
        {
            potionData = Resources.Load<TextAsset>($"{POTION_STRING_ASSET_DATA_PATH}{POTION_DATA}_{TEXT}_{nowCont}").text;
            statusData = Resources.Load<TextAsset>($"{STATUS_STRING_ASSET_DATA_PATH}{STATUS_DATA}_{TEXT}_{nowCont}").text;
            materialData = Resources.Load<TextAsset>($"{MATERIAL_STRING_ASSET_DATA_PATH}{MATERIAL}_{TEXT}_{nowCont}").text;
            trapData = Resources.Load<TextAsset>($"{POTION_STRING_ASSET_DATA_PATH}{TRAP_DATA}_{TEXT}_{nowCont}").text;
        }
        catch (Exception e)
        {
            Debug.LogError($"[DataLoad] 범용 데이터 로드 실패 : {e.Message}");
        }

        try
        {
            // 리스트 변환
            PotionDataList = JsonConvert.DeserializeObject<List<PotionTextData>>(potionData);
            StatusDataList = JsonConvert.DeserializeObject<List<StatusTextData>>(statusData);
            MaterialDataList = JsonConvert.DeserializeObject<List<MaterialTextData>>(materialData);
            TrapDataList = JsonConvert.DeserializeObject<List<TrapTextData>>(trapData);

            // 딕셔너리 가공
            PotionData = PotionDataList?.ToDictionary(x => x.Id) ?? new Dictionary<int, PotionTextData>();
            StatusData = StatusDataList?.ToDictionary(x => x.Id) ?? new Dictionary<int, StatusTextData>();
            MaterialData = MaterialDataList?.ToDictionary(x => x.Id) ?? new Dictionary<int, MaterialTextData>();
            TrapData = TrapDataList?.ToDictionary(x => x.Id) ?? new Dictionary<int, TrapTextData>();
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
    /// 포션 데이터 호출
    /// </summary>
    /// <param name="id">호출하는 데이터 TextClass</param>
    /// <returns>호출된 데이터 Class</returns>
    public PotionTextData LoadPotionData(int id)
    {
        if (PotionData.TryGetValue(id, out PotionTextData data))
            return data;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return null;
        }
    }

    /// <summary>
    /// 버프/디버프 데이터 호출
    /// </summary>
    /// <param name="id">호출하는 데이터 TextClass</param>
    /// <returns>호출된 데이터 Class</returns>
    public StatusTextData LoadStatusData(int id)
    {
        if (StatusData.TryGetValue(id, out StatusTextData data))
            return data;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return null;
        }
    }

    /// <summary>
    /// 재료 데이터 호출
    /// </summary>
    /// <param name="id">호출하는 데이터 TextClass</param>
    /// <returns>호출된 데이터 Class</returns>
    public MaterialTextData LoadMaterialData(int id)
    {
        if (MaterialData.TryGetValue(id, out MaterialTextData data))
            return data;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return null;
        }
    }

    public TrapTextData LoadTrapData(int id)
    {
        if (TrapData.TryGetValue(id, out TrapTextData data))
            return data;
        else
        {
            Debug.LogWarning($"[DataLoad] 현재 언어에 해당하는 ID가 존재하지 않음. {id}");
            return null;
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
