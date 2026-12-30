using UnityEngine;
using UnityEngine.UI;

public class ProfileUI : UIBase
{
    [SerializeField] private ProfileSlot Prefab_Slot;
    [SerializeField] private Transform Parent_Slot;
    [SerializeField] private Button Button_Confirm;
    [SerializeField] private Button Button_Close;

    private void Awake()
    {
        Button_Confirm.onClick.AddListener(OnClickConfirm);
        Button_Close.onClick.AddListener(OnClickClose);
    }

    private void OnClickClose()
    {

    }

    private void OnClickConfirm()
    {

    }
}
