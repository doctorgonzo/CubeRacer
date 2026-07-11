using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetNameView : View
{
    [SerializeField] private Button SetNameButton;
    [SerializeField] private TMPro.TMP_InputField NameEntry;
    [SerializeField] private View CasinoView;

    public override void Initialize()
    {
        SetNameButton.onClick.AddListener(() => { SetNameClick(); });
        base.Initialize();
    }
    public void SetNameClick()
    {
        Player.Instance.SetName(NameEntry.text);
        this.Hide();
        CasinoView.Show();
    }
}
