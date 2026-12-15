using UnityEngine;
using UnityEngine.UI;

public class FoodSlot : MonoBehaviour
{
    [SerializeField] private Image Image_Food;
    [SerializeField] private GameObject Object_Mask;

    private string _foodID;

    private void SetFoodID(string foodID)
    {
        _foodID = foodID;
    }
}
