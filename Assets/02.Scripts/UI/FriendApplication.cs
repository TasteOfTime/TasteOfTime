using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendApplication : MonoBehaviour
{
    [SerializeField] private Image Image_Profile;
    [SerializeField] private TextMeshProUGUI Text_Nickname;
    [SerializeField] private TextMeshProUGUI Text_State;
    [SerializeField] private Button Button_Accept;

    private void Awake()
    {
        Button_Accept.onClick.AddListener(OnClickAccept);
    }

    private void OnClickAccept()
    {

    }
}
