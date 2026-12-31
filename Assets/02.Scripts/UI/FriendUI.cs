using Cysharp.Threading.Tasks;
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

    [SerializeField] private TMP_InputField InputField_Nickname;
    [SerializeField] private Button Button_Submit;

    [SerializeField] private Button Button_Home;

    private void Awake()
    {
        Button_Home.onClick.AddListener(() => OnClickHome().Forget());
    }

    private async UniTask OnClickHome()
    {
        MainUI main = UIManager.Inst.OpenMainUI();
        main.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseFriendUI();
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
