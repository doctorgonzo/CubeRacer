using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.UI;
using UnityEngine.LowLevel;
using TMPro;

public class MultiCamView : View
{
    [SerializeField] private CinemachineVirtualCamera DefaultCam;
    [SerializeField] private CinemachineVirtualCamera FollowCam;
    [SerializeField] private CinemachineVirtualCamera FinishlineCam;
    [SerializeField] private CubeControl CubeController;
    [SerializeField] private Button DefaultButton;
    [SerializeField] private Button FollowButton;
    [SerializeField] private Button FinishButton;
    public TextMeshProUGUI name1;
    public TextMeshProUGUI name2;
    public TextMeshProUGUI name3;
    public TextMeshProUGUI name4;
    public TextMeshProUGUI name5;
    private void Update()
    {
    }
    private void Start()
    {
        DefaultButton.onClick.AddListener(() => { HandleDefaultClick(); });
        FollowButton.onClick.AddListener(() => { HandleFollowClick(); });
        FinishButton.onClick.AddListener(() => { HandleFinishlineClick(); });
        FollowCam.GetComponent<CinemachineTargetGroup>().AddMember(Player.Instance.cube1.transform, 0, 0);
        FollowCam.GetComponent<CinemachineTargetGroup>().AddMember(Player.Instance.cube2.transform, 0, 0);
        FollowCam.GetComponent<CinemachineTargetGroup>().AddMember(Player.Instance.cube3.transform, 0, 0);
        FollowCam.GetComponent<CinemachineTargetGroup>().AddMember(Player.Instance.cube4.transform, 0, 0);
        FollowCam.GetComponent<CinemachineTargetGroup>().AddMember(Player.Instance.cube5.transform, 0, 0);
    }
    public void HandleDefaultClick()
    {
        if (name1.transform.rotation.y  == 1)
        {
            name1.transform.Rotate(0, -180, 0);
            name2.transform.Rotate(0, -180, 0);
            name3.transform.Rotate(0, -180, 0);
            name4.transform.Rotate(0, -180, 0);
            name5.transform.Rotate(0, -180, 0);
        }
        FollowCam.transform.rotation = Quaternion.identity;
        DefaultCam.Priority = 10;
        FollowCam.Priority = 5;
        FinishlineCam.Priority = 1;
    }
    public void HandleFollowClick()
    {
        if(name1.transform.rotation.y == 1)
        {
            name1.transform.Rotate(0, -180, 0);
            name2.transform.Rotate(0, -180, 0);
            name3.transform.Rotate(0, -180, 0);
            name4.transform.Rotate(0, -180, 0);
            name5.transform.Rotate(0, -180, 0);
        }
        FollowCam.Priority = 10;
        DefaultCam.Priority = 5;
        FinishlineCam.Priority = 1;
        switch (Player.Instance.SelectedCube)
        {
            case 1:
                FollowCam.transform.Rotate(0, 20, 0);
                FollowCam.LookAt = FollowCam.GetComponent<CinemachineTargetGroup>().transform;
                FollowCam.Follow = Player.Instance.cube1.transform;
                break;
            case 2:
                FollowCam.transform.Rotate(0, 15, 0);
                FollowCam.LookAt = FollowCam.GetComponent<CinemachineTargetGroup>().transform;
                FollowCam.Follow = Player.Instance.cube2.transform;
                break;
            case 3:
                FollowCam.transform.Rotate(0, 0, 0);
                FollowCam.LookAt = FollowCam.GetComponent<CinemachineTargetGroup>().transform;
                FollowCam.Follow = Player.Instance.cube3.transform;
                break;
            case 4:
                FollowCam.transform.Rotate(0, -15, 0);
                FollowCam.LookAt = FollowCam.GetComponent<CinemachineTargetGroup>().transform;
                FollowCam.Follow = Player.Instance.cube4.transform;
                break;
            case 5:
                FollowCam.transform.Rotate(0, -20, 0);
                FollowCam.LookAt = FollowCam.GetComponent<CinemachineTargetGroup>().transform;
                FollowCam.Follow = Player.Instance.cube5.transform;
                break;
        }
    }
    public void HandleFinishlineClick()
    {
        if (name1.transform.rotation.y == 0)
        {
            name1.transform.Rotate(0, 180, 0);
            name2.transform.Rotate(0, 180, 0);
            name3.transform.Rotate(0, 180, 0);
            name4.transform.Rotate(0, 180, 0);
            name5.transform.Rotate(0, 180, 0);
        }
        FollowCam.transform.rotation = Quaternion.identity;
        FinishlineCam.Priority = 10;
        DefaultCam.Priority = 5;
        FollowCam.Priority = 1;
    }
}
