using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.UI;

public class ProfileSlot : MonoBehaviour
{
    [SerializeField] private Sprite Sprite_Select;
    [SerializeField] private Sprite Sprite_Deselect;

    [SerializeField] private Image Image_Background;
    [SerializeField] private Image Image_Food;
    [SerializeField] private Image Image_Mask;

    [SerializeField] private Button Button_Select;

    private bool _isSelect = false;
    private string _foodID;

    private UserData _userData;
    private CollectionAPI _collectionAPI;

    private Action<string> _onClickSelect;

    private void Awake()
    {
        _collectionAPI = ServiceManager.Inst.GetCollectionAPI();
        _userData = ServiceManager.Inst.GetUserData();

        Button_Select.onClick.AddListener(OnClickSelect);
    }

    private void OnClickSelect()
    {
        _onClickSelect.Invoke(_foodID);

        _isSelect = true;
        SetBackground();
    }

    public async UniTask SetSlot(string foodID, Action<string> onSelectProfile)
    {
        _isSelect = false;
        SetBackground();

        _foodID = foodID;
        string country = GameDataManager.Inst.GetData<FoodData>(foodID).Country;

        Image_Food.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Food/{country}[{foodID}]");

        bool isCollected = await _collectionAPI.CheckCollect(_userData.userID, foodID);

        Image_Mask.gameObject.SetActive(!isCollected);
        Button_Select.interactable = isCollected;

        _onClickSelect = onSelectProfile;
    }

    private void SetBackground()
    {
        if (_isSelect)
        {
            Image_Background.sprite = Sprite_Select;
        }
        else
        {
            Image_Background.sprite = Sprite_Deselect;
        }
    }

    public void Deactive(Action<string> onSelectProfile)
    {
        _onClickSelect -= onSelectProfile;
    }

    public void ResetSlot()
    {
        _isSelect = false;
        SetBackground();
    }
}
