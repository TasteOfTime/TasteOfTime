using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class MainUI : ViewBase
{
    [SerializeField] private PanelSwitcher PanelSwitcher;
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private Button Button_MyPage;
    [SerializeField] private Button Button_Timer;
    [SerializeField] private Button Button_Friend;
    [SerializeField] private Button Button_Dictionary;
    [SerializeField] private Button Button_Quest;
    [SerializeField] private Button Button_Inventory;
    [SerializeField] private Button Button_Setting;

    private void Awake()
    {
        Button_MyPage.onClick.AddListener(() => OnClickMyPage().Forget());
        Button_Timer.onClick.AddListener(() => OnClickTimer().Forget());
        Button_Friend.onClick.AddListener(() => OnClickFriend().Forget());
        Button_Dictionary.onClick.AddListener(() => OnClickDictionary().Forget());
        Button_Quest.onClick.AddListener(OnClickQuest);
        Button_Inventory.onClick.AddListener(OnClickInventory);
        Button_Setting.onClick.AddListener(() => OnClickSetting().Forget());
    }

    private async UniTask OnClickMyPage()
    {
        MyPageUI myPage = UIManager.Inst.OpenMyPageUI();
        myPage.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(myPage.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseMainUI();
    }

    private async UniTask OnClickTimer()
    {
        TimerUI timer = UIManager.Inst.OpenTimerUI();
        timer.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(timer.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseMainUI();
    }

    private async UniTask OnClickFriend()
    {
        FriendUI friend = UIManager.Inst.OpenFriendUI();
        friend.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(friend.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseMainUI();
    }

    private async UniTask OnClickDictionary()
    {
        DictionaryUI dicationary = UIManager.Inst.OpenDictionaryUI();
        dicationary.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(dicationary.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseMainUI();
    }

    private void OnClickQuest()
    {

    }

    private void OnClickInventory()
    {

    }

    private async UniTask OnClickSetting()
    {
        SettingUI setting = UIManager.Inst.OpenSettingUI();
        setting.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(setting.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseMainUI();
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
