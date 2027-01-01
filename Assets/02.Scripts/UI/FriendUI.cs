using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendUI : UIBase
{
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private PanelSwitcher PanelSwitcher;
    [SerializeField] private FriendApplication Prefab_Application;
    [SerializeField] private FriendSlot Prefab_Slot;
    [SerializeField] private Transform Parent_Application;
    [SerializeField] private Transform Parent_Slot;

    [SerializeField] private TMP_InputField InputField_UserID;
    [SerializeField] private Button Button_Submit;

    [SerializeField] private Button Button_Home;

    private FriendAPI _friendAPI;
    private UserData _userData;

    private ObjectPooling<FriendApplication> _applicationPool;
    private List<FriendApplication> _activeApplication = new List<FriendApplication>();

    private ObjectPooling<FriendSlot> _slotPool;
    private List<FriendSlot> _activeSlot = new List<FriendSlot>();

    private void Awake()
    {
        Button_Home.onClick.AddListener(() => OnClickHome().Forget());
        Button_Submit.onClick.AddListener(() => OnClickSubmit().Forget());

        _friendAPI = ServiceManager.Inst.GetFriendAPI();
        _userData = ServiceManager.Inst.GetUserData();

        _applicationPool = new ObjectPooling<FriendApplication>(Prefab_Application, Parent_Application, 5, 10);
        _slotPool = new ObjectPooling<FriendSlot>(Prefab_Slot, Parent_Slot, 5, 10);
    }

    private void OnEnable()
    {
        InputField_UserID.text = "";
        LoadFriendList().Forget();
    }

    private async UniTask OnClickHome()
    {
        MainUI main = UIManager.Inst.OpenMainUI();
        main.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseFriendUI();
    }

    private async UniTask OnClickSubmit()
    {
        string friendID = InputField_UserID.text.Trim();

        if (string.IsNullOrEmpty(friendID))
        {
            return;
        }

        if (friendID == _userData.userID)
        {
            UIManager.Inst.OpenInfoUI("자기 자신에게는 신청할 수 없습니다.");
            return;
        }

        long result = await _friendAPI.SendFriendRequest(_userData.userID, friendID);

        if (result == 200)
        {
            InputField_UserID.text = "";

            await LoadFriendList();
        }
        else if (result == 409)
        {
            UIManager.Inst.OpenInfoUI("이미 친구 신청했거나 친구인 유저입니다.");
        }
        else if (result == 404)
        {
            UIManager.Inst.OpenInfoUI("존재하지 않는 유저입니다.");
        }
        else
        {
            UIManager.Inst.OpenInfoUI("친구 신청에 실패했습니다.");
        }
    }

    private async UniTask LoadFriendList()
    {
        ClearApplication();
        ClearSlot();

        List<FriendData> received = await _friendAPI.GetFriendRequestList(_userData.userID);
        List<FriendData> sent = await _friendAPI.GetSentFriendRequestList(_userData.userID);
        List<FriendData> friends = await _friendAPI.GetFriendList(_userData.userID);

        if (received == null || sent == null || friends == null)
        {
            return;
        }

        foreach (FriendData data in sent)
        {
            FriendApplication application = _applicationPool.Get();

            application.SetApplication(data, true, OnRespondFriend).Forget();
            _activeApplication.Add(application);
        }

        foreach (FriendData data in received)
        {
            FriendApplication application = _applicationPool.Get();

            application.SetApplication(data, false, OnRespondFriend).Forget();
            _activeApplication.Add(application);
        }

        foreach (FriendData data in friends)
        {
            FriendSlot slot = _slotPool.Get();

            slot.SetSlot(data, OnClickFriend).Forget();
            _activeSlot.Add(slot);
        }
    }


    private async void OnRespondFriend(string friendID, bool accept)
    {
        long result = await _friendAPI.RespondFriendRequest(_userData.userID, friendID, accept);

        if (result == 200)
        {
            await LoadFriendList();
        }
        else
        {
            UIManager.Inst.OpenInfoUI("친구 신청 응답에 실패했습니다.");
        }
    }

    private void ClearApplication()
    {
        foreach (FriendApplication application in _activeApplication)
        {
            _applicationPool.Release(application);
        }

        _activeApplication.Clear();
    }

    private void ClearSlot()
    {
        foreach (FriendSlot slot in _activeSlot)
        {
            _slotPool.Release(slot);
        }

        _activeSlot.Clear();
    }

    private void OnClickFriend(string friendID)
    {
        Debug.Log($"선택한 친구 ID: {friendID}");
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
