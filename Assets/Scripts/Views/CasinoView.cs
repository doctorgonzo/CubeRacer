using Unity.Cinemachine;
using FishNet;
using FishNet.Broadcast;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.UI;

public class CasinoView : View
{
    [SerializeField] private View PlayerInfoView;
    [SerializeField] private View MultiCamView;
    [SerializeField] private Button PlaceBetButton;
    [SerializeField] private Slider BetSlider;
    [SerializeField] private TextMeshProUGUI ZeroText;
    [SerializeField] private TextMeshProUGUI BetAmountText;
    [SerializeField] private TextMeshProUGUI WalletText;
    public override void Initialize()
    {
        PlaceBetButton.onClick.AddListener(() => { HandleBetClick(); }) ;
        base.Initialize();
    }
    private void Start()
    {
        BetSlider.maxValue = Player.Instance.Wallet;
        BetSlider.value = 2100f;
        BetAmountText.text = (Player.Instance.Wallet / 2).ToString("C");
    }
    private void Update()
    {
        BetSlider.maxValue = Player.Instance.Wallet;
        BetAmountText.text = (BetSlider.value).ToString("C");
        WalletText.text = $"{Player.Instance.Wallet.ToString("C")}";
    }
    public void HandleBetClick()
    {
        Player.Instance.RemoveMoney(BetSlider.value);
        Player.Instance.SetBet(BetSlider.value);
        this.Hide();
        PlayerInfoView.Show();
        MultiCamView.Show();
        PlayerInfoView piv = FindObjectOfType<PlayerInfoView>();
        piv.UpdateImages();
    }
}
