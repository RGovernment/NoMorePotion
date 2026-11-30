using DG.Tweening;
using R3;
using UnityEngine;
using SF = UnityEngine.SerializeField;

public class CastleGate : MonoBehaviour
{
    [SF] private Transform[] doorLeaves;
    [SF] private float closedLocalY = 0;
    [SF] private GameObject[] walls;
    [SF] private GameObject gatherZone;
    [SF] private float doorSeconds = 1.5f;


    private Quaternion[] openRotations;

    private void Awake()
    {
        openRotations = new Quaternion[doorLeaves.Length];

        for(int i = 0; i < doorLeaves.Length; i++)
            openRotations[i] = doorLeaves[i].localRotation;
    }

    private void Start()
    {
        CastleTeleportManager manager = CastleTeleportManager.Instance;
        if(manager == null)
        {
            Debug.LogWarning("[CastleGate] CastleTeleportManager 없음");
            return;
        }

        Apply(manager.Stage, false);
        manager.StageChanged.Subscribe(s => Apply(s, true)).AddTo(this);
    }

    private void Apply(CastleStage stage, bool animate)
    {
        bool fighting = stage == CastleStage.Fighting;
        foreach (GameObject go in walls)
            go.SetActive(!fighting);

        gatherZone.SetActive(stage == CastleStage.InCastle);

        for (int i =0; i < doorLeaves.Length; i++)
        {
            Transform leaf = doorLeaves[i];
            Quaternion target = fighting ? Quaternion.Euler(0f, closedLocalY, 0f) : openRotations[i];

            leaf.DOKill();

            if (animate)
                leaf.DOLocalRotateQuaternion(target, doorSeconds).SetLink(leaf.gameObject);
            else
                leaf.localRotation = target;
        }
    }
}
