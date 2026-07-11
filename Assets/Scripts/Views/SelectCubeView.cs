using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.UI;

public class SelectCubeView : View
{
    [SerializeField] private Image CubeOneImage;
    [SerializeField] private Image CubeTwoImage;
    [SerializeField] private Image CubeThreeImage;
    [SerializeField] private Image CubeFourImage;
    [SerializeField] private Image CubeFiveImage;
    [SerializeField] private Button PickCubeButton;
    [SerializeField] private Toggle CubeOneToggle;
    [SerializeField] private Toggle CubeTwoToggle;
    [SerializeField] private Toggle CubeThreeToggle;
    [SerializeField] private Toggle CubeFourToggle;
    [SerializeField] private Toggle CubeFiveToggle;
    [SerializeField] private View SetNameView;
    [SerializeField] private View CasinoView;
    [SerializeField] private View MultiCamView;
    public bool firstRace = false;
    //private void Update()
    //{
    //    foreach (Player player in FindObjectsOfType<Player>())
    //    {
    //        if (player != Player.Instance)
    //        {
    //            if (player.PlayerNum != player.PreviousPlayerNum && player.PreviousPlayerNum != 0)
    //            {
    //                player.SelectedCubeImage.SetActive(false);
    //                player.PrevCubeImage.SetActive(true);
    //            }
    //            else if (player.PlayerNum == player.PreviousPlayerNum)
    //            {
    //                player.SelectedCubeImage.SetActive(true);
    //            }
    //            else if (player.PreviousPlayerNum == 0)
    //            {
    //                if (player.SelectedCubeImage)
    //                {
    //                    player.SelectedCubeImage.SetActive(false);
    //                }
    //            }
    //        }
    //    }
    //}
    private void Update()
    {
        foreach (Player player in FindObjectsOfType<Player>())
        {
            if (player != Player.Instance)
            {
                if (player.PlayerNum != player.PreviousPlayerNum && player.PreviousPlayerNum != 0)
                {
                    if (player.SelectedCubeImage != null)
                        player.SelectedCubeImage.SetActive(false);

                    if (player.PrevCubeImage != null)
                        player.PrevCubeImage.SetActive(true);
                }
                else if (player.PlayerNum == player.PreviousPlayerNum)
                {
                    if (player.SelectedCubeImage != null)
                        player.SelectedCubeImage.SetActive(true);
                }
                else if (player.PreviousPlayerNum == 0)
                {
                    if (player.SelectedCubeImage != null)
                        player.SelectedCubeImage.SetActive(false);
                }
            }
        }
    }

    public override void Initialize()
    {
        MultiCamView.Hide();
        PickCubeButton.onClick.AddListener(() => { HandleCubeSelectClick(); });
        CubeOneToggle.onValueChanged.AddListener((bool isOn) => { HandleToggles(CubeOneToggle); });
        CubeTwoToggle.onValueChanged.AddListener((bool isOn) => { HandleToggles(CubeTwoToggle); });
        CubeThreeToggle.onValueChanged.AddListener((bool isOn) => { HandleToggles(CubeThreeToggle); });
        CubeFourToggle.onValueChanged.AddListener((bool isOn) => { HandleToggles(CubeFourToggle); });
        CubeFiveToggle.onValueChanged.AddListener((bool isOn) => { HandleToggles(CubeFiveToggle); });
        base.Initialize();
    }
    public void HandleCubeSelectClick()
    {
        this.Hide();
        SetNameView.Show();
        Player.Instance.SetCubeNum();
    }
    public void HandleToggles(Toggle toggle)
    {
        if (toggle.isOn)
        {
            string strCubeNum = Regex.Replace(toggle.name, "[^0-9]", "");
            int tempCubeNum = Convert.ToInt32(strCubeNum);
            if (tempCubeNum == Player.Instance.PreviousPlayerNum)
            {
                Player.Instance.PreviousPlayerNum = 0;
            }
            Player.Instance.SetPlayerNum(tempCubeNum);
            //Player.Instance.SelectedCubeImage = toggle.transform.parent.gameObject;
            switch (tempCubeNum)
            {
                case 1:
                    Player.Instance.SelectedCubeImage = CubeOneImage.gameObject;
                    break;
                case 2:
                    Player.Instance.SelectedCubeImage = CubeTwoImage.gameObject;
                    break;
                case 3:
                    Player.Instance.SelectedCubeImage = CubeThreeImage.gameObject;
                    break;
                case 4:
                    Player.Instance.SelectedCubeImage = CubeFourImage.gameObject;
                    break;
                case 5:
                    Player.Instance.SelectedCubeImage = CubeFiveImage.gameObject;
                    break;
            }
        }
        else
        {
            string strCubeNum = Regex.Replace(toggle.name, "[^0-9]", "");
            int tempPrevNum = Convert.ToInt32(strCubeNum);
            Player.Instance.SetPrevPlayerNum(tempPrevNum);
            //Player.Instance.PrevCubeImage = toggle.transform.parent.gameObject;
            switch (tempPrevNum)
            {
                case 1:
                    Player.Instance.SelectedCubeImage = CubeOneImage.gameObject;
                    break;
                case 2:
                    Player.Instance.SelectedCubeImage = CubeTwoImage.gameObject;
                    break;
                case 3:
                    Player.Instance.SelectedCubeImage = CubeThreeImage.gameObject;
                    break;
                case 4:
                    Player.Instance.SelectedCubeImage = CubeFourImage.gameObject;
                    break;
                case 5:
                    Player.Instance.SelectedCubeImage = CubeFiveImage.gameObject;
                    break;
            }
        }
    }


}
