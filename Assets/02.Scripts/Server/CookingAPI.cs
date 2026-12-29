using Cysharp.Threading.Tasks;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class CookingAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/users/cooking";

    public async UniTask<long> SaveCookingFood(UserData user, string foodID)
    {
        CookingFoodData data = new CookingFoodData
        {
            userID = user.userID,
            foodID = foodID
        };

        string json = JsonUtility.ToJson(data);
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(BaseURL, "PUT"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            var operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            return request.responseCode;
        }
    }

    public async UniTask<string> GetCookingFood(UserData user)
    {
        string url = BaseURL + "/" + UnityWebRequest.EscapeURL(user.userID);

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            string foodID = request.downloadHandler.text;

            return string.IsNullOrWhiteSpace(foodID) ? null : foodID;
        }
    }

    public async UniTask<long> ResetCookingFood(UserData user)
    {
        string url = BaseURL + "/" + UnityWebRequest.EscapeURL(user.userID);

        using (UnityWebRequest request = new UnityWebRequest(url, "DELETE"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            return request.responseCode;
        }
    }
}
