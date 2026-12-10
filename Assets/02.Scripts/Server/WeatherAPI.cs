using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class WeatherAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/weather/";

    public async UniTask<WeatherData> GetWeather(UserData user)
    {
        using (UnityWebRequest request = new UnityWebRequest(BaseURL + user.userID, "GET"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            return JsonUtility.FromJson<WeatherData>(request.downloadHandler.text);
        }
    }
}