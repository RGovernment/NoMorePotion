using Photon.Realtime;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text codeText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text playerCountText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button joinBtn;

    private const string WAITING_TEXT = "RoomWaiting";
    private const string PLAYING_TEXT = "RoomPlaying";
    private const string FULL_TEXT = "RoomFull";


    public void Bind(RoomInfo room, Action<string> joinCallback)
    {
        nameText.text = RoomProps.GetDisplayName(room);
        codeText.text = room.Name;
        playerCountText.text = $"{room.PlayerCount}/{room.MaxPlayers}";
        
        bool canJoin = room.IsOpen && room.PlayerCount < room.MaxPlayers;
        string openText = canJoin ? WAITING_TEXT : (room.IsOpen ? FULL_TEXT : PLAYING_TEXT);

        statusText.text = CommonDataLoader.Instance.LoadIngameData(openText);

        joinBtn.interactable = canJoin;
        joinBtn.onClick.RemoveAllListeners();
        joinBtn.onClick.AddListener(() => joinCallback(room.Name));

    }

}
