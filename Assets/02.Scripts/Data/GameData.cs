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
        public string Country;
        public string Description;
        public string[] Frame;
    }

    [System.Serializable]
    public class Weather : GameDataBase
    {
        public string[] Food;
    }

    [System.Serializable]
    public class CountryData : GameDataBase
    {
        public string Name;
        public string EnName;
    }
}
