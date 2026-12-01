using UnityEngine;
using Enzeun.Runtime;
using static JJH_Constants;

public class InventoryNoticeRelay : MonoBehaviour
{
    private InventoryNetworkSyncManager subscribed;

    private void Start()
    {
        subscribed = InventoryNetworkSyncManager.Instance;
        if(subscribed == null)
        {
            Debug.LogWarning("[InventoryNoticeRelay] InventoryNetworkSyncManager 없음");
            return;
        }

        subscribed.OnPackMaterialFull += OnPackFull;
    }

    private void OnDestroy()
    {
        subscribed.OnPackMaterialFull -= OnPackFull;
    }

    private void OnPackFull(int materialId)
    {
        string materialName;
        if (PotionDataManager.Instance != null && PotionDataManager.Instance.TryGetMaterialData(materialId, out _))
            materialName = ItemDataLoader.Instance.LoadMaterialData(materialId).Name;
        else
            materialName = CommonDataLoader.Instance.LoadTooltipData(MATERIAL);

        SystemNotice.Show(SystemNoticeType.PackMaterialFull, materialName);
    }
}
