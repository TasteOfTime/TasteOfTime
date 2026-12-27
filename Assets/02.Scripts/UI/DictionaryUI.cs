using Cysharp.Threading.Tasks;
using System.Collections.Generic;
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
    [SerializeField] private FoodSlot Prefab_Food;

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

    private UserData _userData;
    private CountryAPI _countryAPI;

    private int _countryIndex = 0;
    private List<CountryData> _country;
    private List<FoodData> _food;

    private List<UnlockCountry> _unlockCountry;

    private ObjectPooling<FoodSlot> _foodSlot;
    private List<FoodSlot> _activeSlots = new List<FoodSlot>();

    private void Awake()
    {
        _userData = ServiceManager.Inst.GetUserData();
        _countryAPI = ServiceManager.Inst.GetCountryAPI();

        Button_Close.onClick.AddListener(() => OnClickClose().Forget());
        Button_Left.onClick.AddListener(OnClickLeft);
        Button_Right.onClick.AddListener(OnClickRight);

        _country = GameDataManager.Inst.GetAllData<CountryData>();
        _food = GameDataManager.Inst.GetAllData<FoodData>();

        _foodSlot = new ObjectPooling<FoodSlot>(Prefab_Food, Parent_Food, 10, 20);
    }

    private void OnEnable()
    {
        Initialize().Forget();
    }

    private async UniTaskVoid Initialize()
    {
        _unlockCountry = await _countryAPI.GetUnlockList(_userData.userID);

        GameObject_Description.SetActive(false);

        _countryIndex = 0;
        Button_Left.gameObject.SetActive(false);
        Button_Right.gameObject.SetActive(_unlockCountry.Count > 1);

        await SetCountry();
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
        if (_countryIndex <= 0)
        {
            return;
        }

        _countryIndex--;
        SetCountry().Forget();

        GameObject_Description.SetActive(false);

        Button_Left.gameObject.SetActive(_countryIndex > 0);
        Button_Right.gameObject.SetActive(true);
    }

    private void OnClickRight()
    {
        if (_countryIndex >= _unlockCountry.Count - 1)
        {
            return;
        }

        _countryIndex++;
        SetCountry().Forget();

        GameObject_Description.SetActive(false);

        Button_Left.gameObject.SetActive(true);
        Button_Right.gameObject.SetActive(_countryIndex < _unlockCountry.Count - 1);
    }

    private async UniTask SetCountry()
    {
        CountryData country = _country[_countryIndex];

        Image_Country.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Country[{country.ID}]");

        Text_CountryName.text = country.Name;
        Text_EnglishName.text = $"({country.EnName})";

        SetFoodSlot();
    }

    private async UniTask SetDescription(string foodID)
    {
        GameObject_Description.SetActive(true);

        FoodData food = GameDataManager.Inst.GetData<FoodData>(foodID);

        Text_Food.text = food.Name;
        Text_Description.text = food.Description;

        Image_Food.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Food/{food.Country}[{foodID}]");
    }

    private void SetFoodSlot()
    {
        ClearFoodSlot();

        foreach (FoodData food in _food)
        {
            if (food.Country == _unlockCountry[_countryIndex].countryID)
            {
                FoodSlot slot = _foodSlot.Get();
                slot.SetFood(food.ID).Forget();
                slot.OnSelectFood += (foodID) => SetDescription(foodID).Forget();

                _activeSlots.Add(slot);
            }
        }
    }

    private void ClearFoodSlot()
    {
        foreach (FoodSlot slot in _activeSlots)
        {
            slot.OnSelectFood -= (foodID) => SetDescription(foodID).Forget();
            _foodSlot.Release(slot);
        }

        _activeSlots.Clear();
    }

    public PanelSlide GetPanelSlide()
    {
        return PanelSlide;
    }
}
