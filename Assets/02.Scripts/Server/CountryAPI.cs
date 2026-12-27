using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class CountryAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/country/";

    public async UniTask<List<UnlockCountry>> GetUnlockList(string userID)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(BaseURL + "unlock/" + UnityWebRequest.EscapeURL(userID)))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            string json = request.downloadHandler.text;

            UnlockCountryList response = JsonUtility.FromJson<UnlockCountryList>("{\"items\":" + json + "}");

            return response.items;
        }
    }
}
