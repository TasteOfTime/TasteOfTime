using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendSlot : MonoBehaviour
{
    [SerializeField] private Image Image_Profile;
    [SerializeField] private TextMeshProUGUI Text_Nickname;
    [SerializeField] private Button Button_Confirm;

    private void Awake()
    {
        Button_Confirm.onClick.AddListener(OnClickConfirm);
    }

    private void OnClickConfirm()
    {

    }
}
