using UnityEngine;

public class GameData : MonoBehaviour
{
    [System.Serializable]
    public class GameDataBase
    {
        public string ID;
    }

    [System.Serializable]
    public class FoodData : GameDataBase
    {
        public string Name;
        public string Description;
        public string[] Weather;
    }
}
