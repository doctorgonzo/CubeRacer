using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet;
using FishNet.Object;
using FishNet.Connection;
using TMPro;
using Unity.Cinemachine;
using UnityEngine.UI;
using FishNet.Object.Synchronizing;
using Unity.VisualScripting;
using UnityEditor;
using System.Text.RegularExpressions;
using System;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;
using Image = UnityEngine.UI.Image;
using System.Linq;
using System.Xml.Linq;
using FishNet.Demo.AdditiveScenes;

public class CubeControl : NetworkBehaviour
{
    [SerializeField] NewBetView NewBetView;
    public static CubeControl Instance { get; private set; }
    public CinemachineVirtualCamera VCam;
    public CinemachineTargetGroup TargetGroup;
    public int SelectedCube;
    public Image SelectedCubeImage;
    public GameObject cube1;
    public GameObject cube2;
    public GameObject cube3;
    public GameObject cube4;
    public GameObject cube5;
    public GameObject cube1Spawn;
    public GameObject cube2Spawn;
    public GameObject cube3Spawn;
    public GameObject cube4Spawn;
    public GameObject cube5Spawn;
    public GameObject FinishLine;
    public View CasinoView;
    public View SelectCubeView;
    public View PlayerInfoView;
    public List<GameObject> AllCubes;
    private float distanceTraveled1;
    private float distanceTraveled2;
    private float distanceTraveled3;
    private float distanceTraveled4;
    private float distanceTraveled5;
    public TextMeshProUGUI placeText1;
    public TextMeshProUGUI placeText2;
    public TextMeshProUGUI placeText3;
    public TextMeshProUGUI placeText4;
    public TextMeshProUGUI placeText5;
    private readonly SyncVar<float> _speed1 = new SyncVar<float>();
    private readonly SyncVar<float> _speed2 = new SyncVar<float>();
    private readonly SyncVar<float> _speed3 = new SyncVar<float>();
    private readonly SyncVar<float> _speed4 = new SyncVar<float>();
    private readonly SyncVar<float> _speed5 = new SyncVar<float>();
    private float speed1 { get => _speed1.Value; set => _speed1.Value = value; }
    private float speed2 { get => _speed2.Value; set => _speed2.Value = value; }
    private float speed3 { get => _speed3.Value; set => _speed3.Value = value; }
    private float speed4 { get => _speed4.Value; set => _speed4.Value = value; }
    private float speed5 { get => _speed5.Value; set => _speed5.Value = value; }
    private bool spawnCubes = false;
    private bool winnerPicked = false;
    private bool firstRace = false;
    private int winner = 0;
    private List<string> finalPlaces = new List<string>();
    private readonly SyncVar<int> _numOfReady = new SyncVar<int>();
    public int numOfReady { get => _numOfReady.Value; set => _numOfReady.Value = value; }
    private int totalPlayers = 0;
    public readonly SyncTimer Timer = new SyncTimer();
    [SerializeField] MultiCamView multiCam;
    public override void OnStartClient()
    {
        Instance = this;
        base.OnStartClient();
    }
    public void Start()
    {
        if (ClientManager != null)
        {
            totalPlayers = ClientManager.Clients.Count;
        }
    }
    public void Update()
    {
        if (numOfReady == ClientManager.Clients.Count && ClientManager.Clients.Count > 0)
        {
            if (spawnCubes == false)
            {
                SpawnCubes();
                CubeSetup();
                StartTimer();
            }
            if (spawnCubes == true && firstRace == false)
            {
                CubeSetup();
                StartTimer();
            }
        }
        Timer.Update(Time.deltaTime);
        if (Timer.Elapsed > 0 && Timer.Remaining <= 0)
        {
            if (winnerPicked == false)
            {
                TimesUp();
            }
        }
    }
    public void SpawnCubes()
    {
        if (IsServer)
        {
            spawnCubes = true;
            for (int i = 0; i < AllCubes.Count; i++)
            {
                GameObject go = Instantiate(AllCubes[i]);
                InstanceFinder.ServerManager.Spawn(go);
            }
        }
    }
    public void CubeSetup()
    {
        firstRace = true;
        foreach (Player player in FindObjectsOfType<Player>())
        {
            player.VCam = GameObject.Find("VCam").GetComponent<CinemachineVirtualCamera>();
            player.cube1 = GameObject.Find("Cube1(Clone)");
            player.cube2 = GameObject.Find("Cube2(Clone)");
            player.cube3 = GameObject.Find("Cube3(Clone)");
            player.cube4 = GameObject.Find("Cube4(Clone)");
            player.cube5 = GameObject.Find("Cube5(Clone)");
            player.TargetGroup = player.VCam.GetComponent<CinemachineTargetGroup>();
            player.TargetGroup.AddMember(player.cube1.transform, 1, 0);
            player.TargetGroup.AddMember(player.cube2.transform, 1, 0);
            player.TargetGroup.AddMember(player.cube3.transform, 1, 0);
            player.TargetGroup.AddMember(player.cube4.transform, 1, 0);
            player.TargetGroup.AddMember(player.cube5.transform, 1, 0);
            placeText1 = GameObject.FindWithTag("Place1").GetComponent<TextMeshProUGUI>();
            placeText2 = GameObject.FindWithTag("Place2").GetComponent<TextMeshProUGUI>();
            placeText3= GameObject.FindWithTag("Place3").GetComponent<TextMeshProUGUI>();
            placeText4 = GameObject.FindWithTag("Place4").GetComponent<TextMeshProUGUI>();
            placeText5 = GameObject.FindWithTag("Place5").GetComponent<TextMeshProUGUI>();
            switch (player.SelectedCube)
            {
            case 1:
                player.cube1.GetComponentInChildren<TextMeshProUGUI>().text = player.Name;
                player.cube1.GetComponentInChildren<TextMeshProUGUI>().color = player.SelectedCubeImage.GetComponent<Image>().color;
                player.VCam.Follow = player.cube3.transform;
                player.VCam.LookAt = player.TargetGroup.transform;
                player.VCam.transform.Rotate(0, 0, 0);
                break;
            case 2:
                player.cube2.GetComponentInChildren<TextMeshProUGUI>().text = player.Name;
                player.cube2.GetComponentInChildren<TextMeshProUGUI>().color = player.SelectedCubeImage.GetComponent<Image>().color;
                player.VCam.Follow = player.cube3.transform;
                player.VCam.LookAt = player.TargetGroup.transform;
                player.VCam.transform.Rotate(0, 0, 0);
                break;
            case 3:
                player.cube3.GetComponentInChildren<TextMeshProUGUI>().text = player.Name;
                player.cube3.GetComponentInChildren<TextMeshProUGUI>().color = player.SelectedCubeImage.GetComponent<Image>().color;
                player.VCam.Follow = player.cube3.transform;
                player.VCam.LookAt = player.TargetGroup.transform;
                player.VCam.transform.Rotate(0, 0, 0);
                break;
            case 4:
                player.cube4.GetComponentInChildren<TextMeshProUGUI>().text = player.Name;
                player.cube4.GetComponentInChildren<TextMeshProUGUI>().color = player.SelectedCubeImage.GetComponent<Image>().color;
                player.VCam.Follow = player.cube3.transform;
                player.VCam.LookAt = player.TargetGroup.transform;
                player.VCam.transform.Rotate(0, 0, 0);
                break;
            case 5:
                player.cube5.GetComponentInChildren<TextMeshProUGUI>().text = player.Name;
                player.cube5.GetComponentInChildren<TextMeshProUGUI>().color = player.SelectedCubeImage.GetComponent<Image>().color;
                player.VCam.Follow = player.cube3.transform;
                player.VCam.LookAt = player.TargetGroup.transform;
                player.VCam.transform.Rotate(0, 0, 0);
                break;
            }
        }
        multiCam.name1 = GameObject.FindWithTag("Name").GetComponent<TextMeshProUGUI>();
        multiCam.name2 = GameObject.FindWithTag("Name2").GetComponent<TextMeshProUGUI>();
        multiCam.name3 = GameObject.FindWithTag("Name3").GetComponent<TextMeshProUGUI>();
        multiCam.name4 = GameObject.FindWithTag("Name4").GetComponent<TextMeshProUGUI>();
        multiCam.name5 = GameObject.FindWithTag("Name5").GetComponent<TextMeshProUGUI>();
    }
    public void StartTimer()
    {
        Timer.StartTimer(10f, true);
    }
    public void TimesUp()
    {
        foreach (Player player in FindObjectsOfType<Player>())
        {
            if (IsServer)
            {
                player.StartCoroutine(SetSpeeds());
            }
            player.cube1.transform.Translate(Vector3.forward *  speed1 * Time.deltaTime);
            player.cube2.transform.Translate(Vector3.forward * speed2 * Time.deltaTime);
            player.cube3.transform.Translate(Vector3.forward * speed3 * Time.deltaTime);
            player.cube4.transform.Translate(Vector3.forward * speed4 * Time.deltaTime);
            player.cube5.transform.Translate(Vector3.forward * speed5 * Time.deltaTime);
            distanceTraveled1 = player.cube1.transform.position.z - cube1Spawn.transform.position.z;
            distanceTraveled2 = player.cube2.transform.position.z - cube2Spawn.transform.position.z;
            distanceTraveled3 = player.cube3.transform.position.z - cube3Spawn.transform.position.z;
            distanceTraveled4 = player.cube4.transform.position.z - cube4Spawn.transform.position.z;
            distanceTraveled5 = player.cube5.transform.position.z - cube5Spawn.transform.position.z;
           
            var allCubes = new List<GameObject>();
            allCubes.Add(player.cube1);
            allCubes.Add(player.cube2);
            allCubes.Add(player.cube3);
            allCubes.Add(player.cube4);
            allCubes.Add(player.cube5);
            var leaderBoard = allCubes.OrderByDescending(x => x.transform.position.z).ToList();
            UpdatePlaces(leaderBoard);
            foreach (var cube in leaderBoard)
            {
                cube.GetComponentInChildren<PlaceCounter>().PlaceText.text = (leaderBoard.IndexOf(cube) + 1).ToString();
            }
            CheckForWinner(allCubes);
        }
    }

    [Server]
    public void UpdatePlaces(List<GameObject> leaderBoard)
    {
        // Order the leaderboard by position
        //leaderBoard = leaderBoard.OrderByDescending(x => x.transform.position.z).ToList();

        // Update each cube's PlaceText to show its position in the race
        for (int i = 0; i < leaderBoard.Count; i++)
        {
            var cube = leaderBoard[i];
            var placeCounter = cube.GetComponentInChildren<PlaceCounter>();
            if (placeCounter != null)
            {
                int place = i + 1; // Position in the leaderboard (1-based index)
                RpcUpdateCubePlace(cube, place);
            }
        }
    }

    [ObserversRpc]
    private void RpcUpdateCubePlace(GameObject cube, int place)
    {
        var placeCounter = cube.GetComponentInChildren<PlaceCounter>();
        if (placeCounter != null)
        {
            placeCounter.PlaceText.text = place.ToString();
        }
    }


    [Server]
    IEnumerator SetSpeeds()
    {
        speed1 = Random.Range(0.33f, 36.66f);
        speed2 = Random.Range(0.33f, 36.66f);
        speed3 = Random.Range(0.33f, 36.66f);
        speed4 = Random.Range(0.33f, 36.66f);
        speed5 = Random.Range(0.33f, 36.66f);
        yield return new WaitForSeconds(Random.Range(0.35f, 3.33f));
    }

    public void CheckForWinner(List<GameObject> allCubes)
    {
        for (int i = 0; i < allCubes.Count; i++)
        {
            if (allCubes[i].transform.position.z >= FinishLine.transform.position.z)
            {
                if (winnerPicked == false)
                {
                    winnerPicked = true;
                    Debug.Log("WINNER! " + allCubes[i].name);
                    string strCubeNum = Regex.Replace(allCubes[i].name, "[^0-9]", "");
                    int tempCubeNum = Convert.ToInt32(strCubeNum);
                    winner = tempCubeNum;
                    var leaderBoard = allCubes.OrderByDescending(x => x.transform.position.z).ToList();
                    UpdatePlaces(leaderBoard);
                    foreach (Player player in FindObjectsOfType<Player>())
                    {
                        Debug.Log(player.SelectedCube);
                    }
                        ResetCubes();
                }
            }
        }
    }


    public void ResetCubes()
    {
        //after the race ends, open a new view that allows you to change cubes. swap the portraits and keep the wallet/bet
        foreach (Player player in FindObjectsOfType<Player>())
        {
            if (player.SelectedCube == winner)
            {
                player.AddMoney(player.CurrentBet);
            }
            player.cube1.transform.position = cube1Spawn.transform.position;
            player.cube2.transform.position = cube2Spawn.transform.position;
            player.cube3.transform.position = cube3Spawn.transform.position;
            player.cube4.transform.position = cube4Spawn.transform.position;
            player.cube5.transform.position = cube5Spawn.transform.position;
            numOfReady = 0;
            winnerPicked = false;
            RpcShowBettingButtons();
            Timer.StartTimer(10f, true);
            Timer.PauseTimer();
        }
    }

    public void ReadyUp()
    {
        totalPlayers = ClientManager.Clients.Count;
        numOfReady++;
        Debug.Log($"Player ready! {numOfReady}/{totalPlayers} players are ready.");

        // When all players are ready, restart the race
        if (numOfReady >= totalPlayers)
        {
            RestartRace();
        }
    }

    [ServerRpc(RequireOwnership = false)] // Allow any client to send this request
    public void RequestReadyUpServerRpc(NetworkConnection conn = null)
    {
        if (conn != null)
        {
            Debug.Log($"Client {conn.ClientId} requested to Ready Up.");
        }

        ReadyUp(); // Call the original ReadyUp method
    }


    // Method to restart the race
    [Server]
    public void RestartRace()
    {
        // Reset the cubes' positions and any necessary game state
        foreach (Player player in FindObjectsOfType<Player>())
        {
            player.cube1.transform.position = cube1Spawn.transform.position;
            player.cube2.transform.position = cube2Spawn.transform.position;
            player.cube3.transform.position = cube3Spawn.transform.position;
            player.cube4.transform.position = cube4Spawn.transform.position;
            player.cube5.transform.position = cube5Spawn.transform.position;

            // Reset player bet and other state if necessary
            //player.ResetPlayerState();  // Custom method to reset player state (bet, cube selection, etc.)
        }

        // Reset counters and start a new race
        numOfReady = 0; // Reset ready counter
        winnerPicked = false; // Reset winner flag
        //RpcShowBettingButtons(); // Show the betting buttons again
        //Timer.StartTimer(10f, true); // Start the timer for the new race
        //Timer.PauseTimer(); // Pause the timer until all players are ready
        StartTimer();
    }

    [ObserversRpc]
    public void RpcShowBettingButtons()
    {
        NewBetView.Show();  // Show the betting UI
    }

    //public void RestartRace()
    //{
    //    // Reset all cubes' positions to the spawn locations
    //    ResetCubePositions();

    //    // Reset the race-specific variables
    //    ResetRaceVariables();

    //    // Trigger the spawn of cubes again (if necessary)
    //    if (!spawnCubes)
    //    {
    //        SpawnCubes();
    //    }

    //    // Call CubeSetup to initialize and reset the cubes' visual setup
    //    CubeSetup();

    //    // Start the timer again for the new race
    //    StartTimer();
    //}

    //private void ResetCubePositions()
    //{
    //    foreach (Player player in FindObjectsOfType<Player>())
    //    {
    //        player.cube1.transform.position = cube1Spawn.transform.position;
    //        player.cube2.transform.position = cube2Spawn.transform.position;
    //        player.cube3.transform.position = cube3Spawn.transform.position;
    //        player.cube4.transform.position = cube4Spawn.transform.position;
    //        player.cube5.transform.position = cube5Spawn.transform.position;
    //    }
    //}

    //private void ResetRaceVariables()
    //{
    //    numOfReady = 0;      // Reset the number of players ready for the race
    //    winnerPicked = false; // Reset the winner status
    //    distanceTraveled1 = 0; // Reset distance
    //    distanceTraveled2 = 0;
    //    distanceTraveled3 = 0;
    //    distanceTraveled4 = 0;
    //    distanceTraveled5 = 0;
    //}

}
