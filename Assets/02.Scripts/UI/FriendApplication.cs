using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendApplication : MonoBehaviour
{
    [SerializeField] private Image Image_Profile;
    [SerializeField] private TextMeshProUGUI Text_Nickname;
    [SerializeField] private TextMeshProUGUI Text_State;
    [SerializeField] private Button Button_Accept;
    [SerializeField] private Button Button_Reject;

    private string _userID;
    private Action<string, bool> _onRespond;

    private void Awake()
    {
        Button_Accept.onClick.AddListener(() => OnClickRespond(true));
        Button_Reject.onClick.AddListener(() => OnClickRespond(false));
    }

    private void OnClickRespond(bool accept)
    {
        _onRespond?.Invoke(_userID, accept);
    }

    public async UniTask SetApplication(FriendData data, bool isSent, Action<string, bool> onRespond)
    {
        _userID = data.userID;
        Text_Nickname.text = data.nickname;

        Text_State.gameObject.SetActive(isSent);
        Text_State.text = isSent ? "대기중..." : "";

        Button_Accept.gameObject.SetActive(!isSent);
        Button_Reject.gameObject.SetActive(!isSent);

        _onRespond = onRespond;

        if (string.IsNullOrEmpty(data.profile))
        {
            Image_Profile.sprite = await ResourceManager.Inst.LoadSprite("Sprite/Button[Profile]");
            return;
        }

        FoodData food = GameDataManager.Inst.GetData<FoodData>(data.profile);
        Image_Profile.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Food/{food.Country}[{data.profile}]");
    }
}
