using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendSlot : MonoBehaviour
{
    [SerializeField] private Image Image_Profile;
    [SerializeField] private TextMeshProUGUI Text_Nickname;
    [SerializeField] private Button Button_Confirm;

    private string _userID;
    private Action<string> _onConfirm;

    private void Awake()
    {
        Button_Confirm.onClick.AddListener(OnClickConfirm);
    }

    private void OnClickConfirm()
    {
        _onConfirm?.Invoke(_userID);
    }

    public async UniTask SetSlot(FriendData data, Action<string> onConfirm)
    {
        _userID = data.userID;
        Text_Nickname.text = data.nickname;
        _onConfirm = onConfirm;

        if (string.IsNullOrEmpty(data.profile))
        {
            Image_Profile.sprite = await ResourceManager.Inst.LoadSprite("Sprite/Button[Profile]");
            return;
        }

        FoodData food = GameDataManager.Inst.GetData<FoodData>(data.profile);
        Image_Profile.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Food/{food.Country}[{data.profile}]");
    }
}