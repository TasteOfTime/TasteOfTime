using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DictionaryUI : UIBase
{
    [SerializeField] private Transform Parent_Food;
    [SerializeField] private GameObject Prefab_Food;

    [SerializeField] private Button Button_Close;
    [SerializeField] private Button Button_Right;
    [SerializeField] private Button Button_Left;

    [SerializeField] private Image Image_Country;
    [SerializeField] private TextMeshProUGUI Text_CountryName;
    [SerializeField] private TextMeshProUGUI Text_EnglishName;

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


}
