using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoUI : UIBase
{
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private TextMeshProUGUI Text_Info;
    [SerializeField] private Button Button_Close;

    private void Awake()
    {
        Button_Close.onClick.AddListener(OnClickClose);
    }

    private void OnClickClose()
    {
        PanelSlide.SlideOut(Vector2.down, () => UIManager.Inst.CloseInfoUI());
    }

    public void SetInfoText(string text)
    {
        Text_Info.text = text;
    }
}
