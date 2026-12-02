using Cysharp.Threading.Tasks;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class UserAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/users/";

    public async UniTask<string> Register(UserData user)
    {
        string json = JsonUtility.ToJson(user);
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(BaseURL + "register", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            await request.SendWebRequest().ToUniTask();

            if (request.result == UnityWebRequest.Result.Success)
            {
                return request.downloadHandler.text;
            }
            else
            {
                Debug.LogError(request.error);
                Debug.LogError(request.downloadHandler.text);

                throw new System.Exception(request.downloadHandler.text);
            }
        }
    }
}
