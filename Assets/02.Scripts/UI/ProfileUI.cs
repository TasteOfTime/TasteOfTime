using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProfileUI : UIBase
{
    [SerializeField] private ProfileSlot Prefab_Slot;
    [SerializeField] private Transform Parent_Slot;
    [SerializeField] private Button Button_Confirm;
    [SerializeField] private Button Button_Close;

    private string _profile;

    private UserAPI _userAPI;
    private UserData _userData;

    private List<ProfileSlot> _activeSlot = new List<ProfileSlot>();

    private void Awake()
    {
        Button_Confirm.onClick.AddListener(() => OnClickConfirm().Forget());
        Button_Close.onClick.AddListener(OnClickClose);

        _userAPI = ServiceManager.Inst.GetUserAPI();
        _userData = ServiceManager.Inst.GetUserData();
    }

    private void OnEnable()
    {
        SetSlot();
    }

    private void OnDisable()
    {
        foreach (ProfileSlot slot in _activeSlot)
        {
            slot.Deactive(SelectSlot);
        }
    }

    private void OnClickClose()
    {
        UIManager.Inst.OpenMyPageUI();
        UIManager.Inst.CloseProfileUI();
    }

    private async UniTask OnClickConfirm()
    {
        long status = await _userAPI.UpdateProfile(_userData, _profile);

        if (status >= 200 && status < 300)
        {
            _userData.profile = _profile;
            UIManager.Inst.OpenMyPageUI();
            UIManager.Inst.CloseProfileUI();
        }
        else
        {
            UIManager.Inst.OpenInfoUI("프로필 이미지 수정에\n실패했습니다.");
        }
    }

    private void SetSlot()
    {
        List<FoodData> food = GameDataManager.Inst.GetDataList<FoodData>();
        int index = 0;

        while (_activeSlot.Count < food.Count)
        {
            ProfileSlot slot = Instantiate(Prefab_Slot, Parent_Slot);
            _activeSlot.Add(slot);
        }

        foreach (ProfileSlot slot in _activeSlot)
        {
            slot.SetSlot(food[index].ID, SelectSlot).Forget();
            index++;
        }
    }

    private void SelectSlot(string profile)
    {
        ResetAllSelect();

        _profile = profile;
    }

    private void ResetAllSelect()
    {
        foreach (ProfileSlot slot in _activeSlot)
        {
            slot.ResetSlot();
        }
    }
}
