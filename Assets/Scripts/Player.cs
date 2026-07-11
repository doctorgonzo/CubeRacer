using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Collections;
using Unity.Cinemachine;
using TMPro;
using FishNet.Connection;

public class PlayerNumManager : MonoBehaviour
{
    private static int nextPlayerNum = 1;
    public static int GetNextPlayerNum()
    {
        return nextPlayerNum++;
    }
}
public class Player : NetworkBehaviour
{
    public static Player Instance { get; private set; }
    // SyncVars are server-authoritative. To preserve the old "[ServerRpc] set" behavior,
    // each property setter routes the write to the server via a ServerRpc, then the server
    // assigns the SyncVar's Value which syncs down to all clients.
    private readonly SyncVar<int> _playerNum = new SyncVar<int>();
    public int PlayerNum { get => _playerNum.Value; private set => Server_SetPlayerNum(value); }
    [ServerRpc] private void Server_SetPlayerNum(int value) => _playerNum.Value = value;

    private readonly SyncVar<int> _previousPlayerNum = new SyncVar<int>();
    public int PreviousPlayerNum { get => _previousPlayerNum.Value; set => Server_SetPreviousPlayerNum(value); }
    [ServerRpc] private void Server_SetPreviousPlayerNum(int value) => _previousPlayerNum.Value = value;

    private readonly SyncVar<float> _wallet = new SyncVar<float>();
    public float Wallet { get => _wallet.Value; private set => Server_SetWallet(value); }
    [ServerRpc] private void Server_SetWallet(float value) => _wallet.Value = value;

    private readonly SyncVar<float> _currentBet = new SyncVar<float>();
    public float CurrentBet { get => _currentBet.Value; private set => Server_SetCurrentBet(value); }
    [ServerRpc] private void Server_SetCurrentBet(float value) => _currentBet.Value = value;

    private readonly SyncVar<string> _name = new SyncVar<string>();
    public string Name { get => _name.Value; private set => Server_SetName(value); }
    [ServerRpc(RunLocally = true)] private void Server_SetName(string value) => _name.Value = value;

    private readonly SyncVar<int> _selectedCube = new SyncVar<int>();
    public int SelectedCube { get => _selectedCube.Value; private set => Server_SetSelectedCube(value); }
    [ServerRpc] private void Server_SetSelectedCube(int value) => _selectedCube.Value = value;

    private readonly SyncVar<GameObject> _selectedCubeImage = new SyncVar<GameObject>();
    public GameObject SelectedCubeImage { get => _selectedCubeImage.Value; set => Server_SetSelectedCubeImage(value); }
    [ServerRpc] private void Server_SetSelectedCubeImage(GameObject value) => _selectedCubeImage.Value = value;

    private readonly SyncVar<GameObject> _prevCubeImage = new SyncVar<GameObject>();
    public GameObject PrevCubeImage { get => _prevCubeImage.Value; set => Server_SetPrevCubeImage(value); }
    [ServerRpc] private void Server_SetPrevCubeImage(GameObject value) => _prevCubeImage.Value = value;
    [SerializeField] private bool timerStarted = false;
    [SerializeField] public GameObject cube1;
    [SerializeField] public GameObject cube2;
    [SerializeField] public GameObject cube3;
    [SerializeField] public GameObject cube4;
    [SerializeField] public GameObject cube5;
    [SerializeField] public List<GameObject> AllCubes;
    [SerializeField] private GameObject FinishLine;
    [SerializeField] public CinemachineVirtualCamera VCam;
    private CubeControl cubeControl;
    private PlayerInfoView playerInfoView;
    public CinemachineTargetGroup TargetGroup;
    private readonly SyncVar<bool> _spawnedCubes = new SyncVar<bool>();
    private bool spawnedCubes { get => _spawnedCubes.Value; set => _spawnedCubes.Value = value; }
    public override void OnStartServer()
    {
        base.OnStartServer();
        // Starting balance. (Previously set via the Inspector's [SerializeField] value,
        // which SyncVar<T> no longer supports, so it's assigned here on the server.)
        _wallet.Value = 10000f;
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        PlayerNum = PlayerNumManager.GetNextPlayerNum();
        if (!IsOwner)return;
        Instance = this;
        ViewManager.Instance.Initialize();
        cubeControl = GameObject.Find("CubeMaster").GetComponent<CubeControl>();
    }
    private void Update()
    {
        if(!IsOwner) return;
    }
    public void SetName(string selectedName)
    {
        Name = selectedName;
        OnNameSet?.Invoke();
    }
    public void AddMoney(float moneyToAdd)
    {
        Wallet += moneyToAdd;
        OnBalanceChanged?.Invoke();
    }
    public void RemoveMoney(float moneyToRemove)
    {
        Wallet -= moneyToRemove;
        OnBalanceChanged?.Invoke();
    }
    public void SetPlayerNum(int selectedCube)
    {
        PlayerNum = selectedCube;
    }
    public void SetPrevPlayerNum(int prevSelectedCube)
    {
        PreviousPlayerNum = prevSelectedCube;
    }
    public void SetCubeNum()
    {
        SelectedCube = PlayerNum;
        OnCubeSet?.Invoke();
    }
    [ServerRpc(RunLocally =true)]
    public void SetBet(float betAmount)
    {
        CurrentBet = betAmount;
        OnBetMade?.Invoke();
        var cubeControl = GameObject.Find("CubeMaster").GetComponent<CubeControl>();
        cubeControl.numOfReady++;
    }
    [ServerRpc(RunLocally =true) ]
    public void SetNewBet(float betAmount)
    {
        CurrentBet = betAmount;
        OnBetMade?.Invoke();
    }
    
    public event System.Action OnBetMade;
    public event System.Action OnNameSet;
    public event System.Action OnCubeSet;
    public event System.Action OnBalanceChanged;

}
