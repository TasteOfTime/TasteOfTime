using Cysharp.Threading.Tasks;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class UserAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/users/";

    public async UniTask<long> Register(UserData user)
    {
        string json = JsonUtility.ToJson(user);
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(BaseURL + "register", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone);

            return request.responseCode;
        }
    }

    public async UniTask<long> Login(UserData user)
    {
        string json = JsonUtility.ToJson(user);
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(BaseURL + "login", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone);

            return request.responseCode;
        }
    }
}
