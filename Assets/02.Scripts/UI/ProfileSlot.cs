using UnityEngine;
using UnityEngine.UI;

public class ProfileSlot : MonoBehaviour
{
    [SerializeField] private Sprite Sprite_Select;
    [SerializeField] private Sprite Sprite_Deselect;

    [SerializeField] private Image Image_Background;
    [SerializeField] private Image Image_Mask;

    [SerializeField] private Button Button_Select;

    private bool _isSelect = false;

    private void Awake()
    {
        Button_Select.onClick.AddListener(OnClickSelect);
    }

    private void OnClickSelect()
    {

    }
}
