using UnityEngine;
using System.Collections.Generic;
using Photon.Pun;

public class CastleGatherZone : MonoBehaviour
{
    private HashSet<Collider> localColliders = new HashSet<Collider>();


    private void OnTriggerEnter(Collider other)
    {
        if (!IsLocalPlayerCollider(other))
            return;

        bool wasEmpty = localColliders.Count == 0;
        localColliders.Add(other);

        if (wasEmpty)           // 처음 들어왔을때
            SetLocalGather(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!localColliders.Remove(other))
            return;

        if(localColliders.Count == 0)
            SetLocalGather(false);
    }

    private void OnDisable()
    {
        bool wasInside = localColliders.Count > 0;
        localColliders.Clear();
        
        if (wasInside)
            SetLocalGather(false);
    }

    private void SetLocalGather(bool value)
    {
        if (!PhotonNetwork.InRoom)
            return;

        PhotonNetwork.LocalPlayer.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { PlayerProps.IN_GATHER, value } });
    }

    private static bool IsLocalPlayerCollider(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();
        return player != null && player.IsLocalPlayer;
    }
}
