using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.UI;

public class FoodSlot : MonoBehaviour
{
    [SerializeField] private Image Image_Food;
    [SerializeField] private GameObject Object_Mask;
    [SerializeField] private Button Button_Food;

    private CollectionAPI _collectionAPI;
    private UserData _userData;

    private string _foodID;
    private bool _isCollected;

    public Action<string> OnSelectFood;

    private void Awake()
    {
        Button_Food.onClick.AddListener(OnClickFood);
    }

    private void Start()
    {
        _collectionAPI = ServiceManager.Inst.GetCollectionAPI();
        _userData = ServiceManager.Inst.GetUserData();
    }

    private void OnClickFood()
    {
        OnSelectFood?.Invoke(_foodID);
    }

    public async UniTask SetFood(string foodID)
    {
        FoodData food = GameDataManager.Inst.GetData<FoodData>(foodID);
        _foodID = foodID;

        Image_Food.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Food/{food.Country}[{foodID}]");

        CheckCollection().Forget();
    }

    private async UniTask CheckCollection()
    {
        _isCollected = await _collectionAPI.CheckCollect(_userData.userID, _foodID);

        Button_Food.interactable = _isCollected;
        Object_Mask.SetActive(!_isCollected);
    }
}
