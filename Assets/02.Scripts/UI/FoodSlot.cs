using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class FoodSlot : MonoBehaviour
{
    [SerializeField] private Image Image_Food;
    [SerializeField] private GameObject Object_Mask;
    [SerializeField] private Button Button_Food;

    private string _foodID;
    private string _isCollected;

    private void Awake()
    {
        Button_Food.onClick.AddListener(OnClickFood);
    }

    private void OnClickFood()
    {

    }

    public async UniTask SetFood(string foodID)
    {
        FoodData food = GameDataManager.Inst.GetData<FoodData>(foodID);
        _foodID = foodID;

        Image_Food.sprite = await ResourceManager.Inst.LoadSprite($"Sprite/Food/{food.Country}[{foodID}]");
    }
}
