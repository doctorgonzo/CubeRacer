using Unity.Cinemachine;
using FishNet;
using FishNet.Managing.Client;
using FishNet.Object;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfoView : View
{
    public event System.Action OnCubesSpawned;
    [SerializeField] public List<Image> AllPlayerImages;
    [SerializeField] private List<TextMeshProUGUI> AllPlayerNames;
    [SerializeField] private List<TextMeshProUGUI> AllPlayerWallets;
    [SerializeField] private List<TextMeshProUGUI> AllPlayerBets;
    [SerializeField] private Button DisconnectButton;
    [SerializeField] private GameObject Cube1;
    [SerializeField] private GameObject Cube2;
    [SerializeField] private GameObject Cube3;
    [SerializeField] private GameObject Cube4;
    [SerializeField] private GameObject Cube5;
    private List<GameObject> AllCubes = new List<GameObject>();
    [SerializeField] private Image PlayerOneImage;
    [SerializeField] private Image PlayerTwoImage;
    [SerializeField] private Image PlayerThreeImage;
    [SerializeField] private Image PlayerFourImage;
    [SerializeField] private Image PlayerFiveImage;
    [SerializeField] private TextMeshProUGUI PlayerOneName;
    [SerializeField] private TextMeshProUGUI PlayerTwoName;
    [SerializeField] private TextMeshProUGUI PlayerThreeName;
    [SerializeField] private TextMeshProUGUI PlayerFourName;
    [SerializeField] private TextMeshProUGUI PlayerFiveName;
    [SerializeField] private TextMeshProUGUI PlayerOneBet;
    [SerializeField] private TextMeshProUGUI PlayerTwoBet;
    [SerializeField] private TextMeshProUGUI PlayerThreeBet;
    [SerializeField] private TextMeshProUGUI PlayerFourBet;
    [SerializeField] private TextMeshProUGUI PlayerFiveBet;
    [SerializeField] private TextMeshProUGUI PlayerOneWallet;
    [SerializeField] private TextMeshProUGUI PlayerTwoWallet;
    [SerializeField] private TextMeshProUGUI PlayerThreeWallet;
    [SerializeField] private TextMeshProUGUI PlayerFourWallet;
    [SerializeField] private TextMeshProUGUI PlayerFiveWallet;
    [SerializeField] private TMPro.TextMeshProUGUI WalletText;
    [SerializeField] private TextMeshProUGUI CountDownText;
    [SerializeField] private View CasinoView;
    private bool clientSpawned = false;
    private bool startCountdown = false;
    private float raceCountdown = 10.00f;
    private void Start()
    {
        AllCubes.Add(Cube1);
        AllCubes.Add(Cube2);
        AllCubes.Add(Cube3);
        AllCubes.Add(Cube4);
        AllCubes.Add(Cube5);
        DisconnectButton.onClick.AddListener(() => { DisconnectPressed(); });
    }
    public void DisconnectPressed()
    {
        InstanceFinder.ClientManager.StopConnection();
        Application.Quit();
    }
    private void Update()
    {
        CountDownText.text = $"{CubeControl.Instance.Timer.Remaining.ToString("F2")} until next race.";
        if (CubeControl.Instance.Timer.Remaining <= 0 && CubeControl.Instance.Timer.Elapsed > 0)
        {
            CountDownText.enabled = false;
        }
        if (CubeControl.Instance.Timer.Remaining > 0)
        {
            CountDownText.enabled = true;
        }
        WalletText.text = Player.Instance.Wallet.ToString("C");
        for (int i = 0; i < AllPlayerImages.Count; i++)
        {
            foreach (Player player in FindObjectsOfType<Player>())
            {
                if (player != Player.Instance)
                {
                    if (i == player.SelectedCube - 1)
                    {
                        AllPlayerImages[i].gameObject.SetActive(true);
                        AllPlayerImages[i].color = player.SelectedCubeImage.GetComponent<Image>().color;
                        AllPlayerNames[i].text = player.Name;
                        AllPlayerWallets[i].text = $"Funds Left: {player.Wallet.ToString("C")}";
                        AllPlayerBets[i].text = $"Current Bet: {player.CurrentBet.ToString("C")}";
                    }
                }
                else
                {
                    if (i == player.SelectedCube - 1)
                    {
                        AllPlayerImages[i].gameObject.SetActive(true);
                        AllPlayerImages[i].color = player.SelectedCubeImage.GetComponent<Image>().color;
                        AllPlayerNames[i].text = player.Name;
                        AllPlayerWallets[i].text = $"Funds Left: {player.Wallet.ToString("C")}";
                        AllPlayerBets[i].text = $"Current Bet: {player.CurrentBet.ToString("C")}";
                    }
                }
            }
        }
    }

    public void UpdateImages()
    {
        for (int i = 0; i < AllPlayerImages.Count; i++)
        {
            if (i == Player.Instance.SelectedCube-1)
            {
                AllPlayerImages[i].gameObject.SetActive(true);
            }
        }
    }
}
