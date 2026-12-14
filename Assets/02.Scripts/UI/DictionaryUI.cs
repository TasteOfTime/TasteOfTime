using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DictionaryUI : UIBase
{
    [Header("패널")]
    [SerializeField] private PanelSlide PanelSlide;
    [SerializeField] private PanelSwitcher PanelSwitcher;

    [Header("슬롯")]
    [SerializeField] private Transform Parent_Food;
    [SerializeField] private GameObject Prefab_Food;

    [Header("버튼")]
    [SerializeField] private Button Button_Close;
    [SerializeField] private Button Button_Right;
    [SerializeField] private Button Button_Left;

    [Header("국가")]
    [SerializeField] private Image Image_Country;
    [SerializeField] private TextMeshProUGUI Text_CountryName;
    [SerializeField] private TextMeshProUGUI Text_EnglishName;

    [Header("음식")]
    [SerializeField] private Image Image_Food;
    [SerializeField] private TextMeshProUGUI Text_Food;
    [SerializeField] private TextMeshProUGUI Text_Description;
    [SerializeField] private GameObject GameObject_Description;

    private void Awake()
    {
        
    }

    private void OnEnable()
    {
        GameObject_Description.SetActive(false);
    }

    private void OnClickClose()
    {

    }

    private void OnClickLeft()
    {

    }

    private void OnClickRight()
    {

    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
