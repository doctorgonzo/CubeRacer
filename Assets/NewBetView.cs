using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewBetView : View
{
    [SerializeField] private CubeControl cubeControl;
    [SerializeField] private PlayerInfoView playerInfoView;
    [SerializeField] private CasinoView casinoView;
    [SerializeField] private MultiCamView multiCamView;
    [SerializeField] private Button keepCubeButton;
    [SerializeField] private Button changeCubeButton;
    [SerializeField] private Button placeNewBetButton;
    [SerializeField] private Slider newBetSlider;
    [SerializeField] private TextMeshProUGUI betAmount;
    [SerializeField] private TextMeshProUGUI walletAmount;
    [SerializeField] private ToggleGroup allToggles;
    [SerializeField] private List<Toggle> toggles;  // List of toggles
    [SerializeField] private List<Image> toggleImages;  // Corresponding images for toggles
    private bool isChangingCube = false;

    private void Start()
    {
        // Button Listeners
        keepCubeButton.onClick.AddListener(KeepCubeClick);
        changeCubeButton.onClick.AddListener(ChangeCubeClick);
        placeNewBetButton.onClick.AddListener(PlaceNewBetClick);
        newBetSlider.maxValue = Player.Instance.Wallet;
        newBetSlider.value = Player.Instance.Wallet / 2;
        newBetSlider.gameObject.SetActive(true);
        betAmount.text = newBetSlider.value.ToString("C");
        walletAmount.text = $"{Player.Instance.Wallet.ToString("C")}";
        // Toggle Listeners
        for (int i = 0; i < toggles.Count; i++)
        {
            int cubeIndex = i + 1;  // Cube number (1-based)
            toggles[i].onValueChanged.AddListener((bool isOn) => { HandleToggleChange(isOn, cubeIndex); });
        }
    }

    private void Update()
    {
        if (isChangingCube)
        {
            foreach (Player player in FindObjectsOfType<Player>())
            {
                if (player != Player.Instance)
                {
                    if (player.PlayerNum != player.PreviousPlayerNum && player.PreviousPlayerNum != 0)
                    {
                        player.SelectedCubeImage.SetActive(false);
                        player.PrevCubeImage.SetActive(true);
                    }
                    else if (player.PlayerNum == player.PreviousPlayerNum)
                    {
                        player.SelectedCubeImage.SetActive(true);
                    }
                    else if (player.PreviousPlayerNum == 0 && player.SelectedCubeImage != null)
                    {
                        player.SelectedCubeImage.SetActive(false);
                    }
                }
            }
        }
        newBetSlider.maxValue = Player.Instance.Wallet;
        betAmount.text = (newBetSlider.value).ToString("C");
        walletAmount.text = $"{Player.Instance.Wallet.ToString("C")}";
    }

    public void KeepCubeClick()
    {
        //isChangingCube = false;
        //newBetSlider.gameObject.SetActive(false);
        //placeNewBetButton.gameObject.SetActive(false);
        //cubeControl.RestartRace();
        //this.Hide();
        if (CubeControl.Instance != null)
        {
            // Call the server to notify that this player is ready
            CubeControl.Instance.RequestReadyUpServerRpc();
        }
        Player.Instance.SetNewBet(newBetSlider.value);
        Player.Instance.RemoveMoney(newBetSlider.value);
        // Disable the button to prevent multiple clicks
        this.Hide();
        // Optionally, you can hide or disable other betting UI elements if needed
    }

    public void ChangeCubeClick()
    {
        isChangingCube = true;
        newBetSlider.gameObject.SetActive(true);
        placeNewBetButton.gameObject.SetActive(true);
        changeCubeButton.gameObject.SetActive(false);
        keepCubeButton.gameObject.SetActive(false);
        Player.Instance.SetPlayerNum(0);
        foreach (var toggle in toggleImages)
        {
            toggle.gameObject.SetActive(true);
        }
    }

    public void PlaceNewBetClick()
    {
        isChangingCube = false;
        int newBetAmount = Mathf.FloorToInt(newBetSlider.value);
        Player.Instance.SetBet(newBetAmount);

        // Resetting the UI
        newBetSlider.gameObject.SetActive(false);
        placeNewBetButton.gameObject.SetActive(false);
        keepCubeButton.gameObject.SetActive(true);
        changeCubeButton.gameObject.SetActive(true);

        Debug.Log($"New bet placed: {newBetAmount}");
    }

    private void HandleToggleChange(bool isOn, int cubeNum)
    {
        if (isOn)
        {
            // Update selected cube
            Player.Instance.SetPlayerNum(cubeNum);
            Player.Instance.SelectedCubeImage = toggleImages[cubeNum - 1].gameObject;
            Debug.Log($"Selected Cube: {cubeNum}");
        }
        else
        {
            Player.Instance.PreviousPlayerNum = cubeNum;
            Player.Instance.PrevCubeImage = toggleImages[cubeNum - 1].gameObject;
        }
    }
}
