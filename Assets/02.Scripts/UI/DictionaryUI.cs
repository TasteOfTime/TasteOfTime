using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static GameData;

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

    private int _countryIndex = 0;
    private List<CountryData> _country;

    private void Awake()
    {
        Button_Close.onClick.AddListener(() => OnClickClose().Forget());
        Button_Left.onClick.AddListener(OnClickLeft);
        Button_Right.onClick.AddListener(OnClickRight);

        _country = GameDataManager.Inst.GetAllData<CountryData>();
    }

    private void OnEnable()
    {
        GameObject_Description.SetActive(false);
        Button_Left.gameObject.SetActive(false);

        _countryIndex = 0;
        SetCountry().Forget();
    }

    private async UniTask OnClickClose()
    {
        MainUI main = UIManager.Inst.OpenMainUI();
        main.gameObject.SetActive(false);

        await PanelSwitcher.SwitchTo(main.GetPanelSlide(), Vector2.right, Vector2.right);
        UIManager.Inst.CloseDictionaryUI();
    }

    private void OnClickLeft()
    {
        _countryIndex--;
        SetCountry().Forget();

        if (_countryIndex <= 0)
        {
            Button_Left.gameObject.SetActive(false);
        }
        
        if (Button_Right.gameObject.activeSelf == false)
        {
            Button_Right.gameObject.SetActive(true);
        }
    }

    private void OnClickRight()
    {
        _countryIndex++;
        SetCountry().Forget();

        if (_countryIndex >= _country.Count - 1)
        {
            Button_Right.gameObject.SetActive(false);
        }

        if (Button_Left.gameObject.activeSelf == false)
        {
            Button_Left.gameObject.SetActive(true);
        }
    }

    private async UniTask SetCountry()
    {
        CountryData country = _country[_countryIndex];

        Image_Country.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Country[{_country[_countryIndex].ID}]");
        Text_CountryName.text = country.Name;
        Text_EnglishName.text = $"({country.EnName})";
    }

    private void SetFoodSlot()
    {

    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
