using FishNet;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConnectionView : View
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button joinButton;
    public override void Initialize()
    {
        hostButton.onClick.AddListener(() => { InstanceFinder.ServerManager.StartConnection(); InstanceFinder.ClientManager.StartConnection(); });
        joinButton.onClick.AddListener(() => { InstanceFinder.ClientManager.StartConnection(); });
        base.Initialize();
    }
}
