using Cysharp.Threading.Tasks;
using NUnit.Framework;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class CollectionAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/collect";

    public async UniTask<bool> SaveCollect(string userID, string foodID)
    {
        Collection data = new Collection { userID = userID, foodID = foodID };

        string json = JsonUtility.ToJson(data);

        using UnityWebRequest request = new UnityWebRequest(BaseURL, "POST");

        request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));

        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        var operation = request.SendWebRequest();
        await UniTask.WaitUntil(() => operation.isDone);

        if (request.result == UnityWebRequest.Result.Success)
        {
            return true;
        }

        return false;
    }

    public async UniTask<bool> CheckCollect(string userID, string foodID)
    {
        string url = $"{BaseURL}/check" + $"?userID={UnityWebRequest.EscapeURL(userID)}" + $"&foodID={UnityWebRequest.EscapeURL(foodID)}";

        using UnityWebRequest request = UnityWebRequest.Get(url);

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        await UniTask.WaitUntil(() => operation.isDone);

        if (request.result != UnityWebRequest.Result.Success)
        {
            return false;
        }

        return bool.TryParse(request.downloadHandler.text, out bool result) && result;
    }
}
