using UnityEngine;
using Enzeun.Runtime;
using Enzeun.SO;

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
        if (PotionDataManager.Instance != null && PotionDataManager.Instance.TryGetMaterialData(materialId, out MaterialData data))
            materialName = data.materialName;
        else
            //--Localization--
            materialName = "재료";

        SystemNotice.Show(SystemNoticeType.PackMaterialFull, materialName);
    }
}
