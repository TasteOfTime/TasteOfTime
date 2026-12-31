using Cysharp.Threading.Tasks;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class TimerAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/timer/";

    public async UniTask<long> SaveTimer(TimerData timer)
    {
        string json = JsonUtility.ToJson(timer);
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(BaseURL + "save", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone);

            return request.responseCode;
        }
    }

    public async UniTask<long> GetTodayTimer(UserData user)
    {
        using (UnityWebRequest request = new UnityWebRequest(BaseURL + $"today/{user.userID}", "GET"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                return -1;
            }

            return long.Parse(request.downloadHandler.text);
        }
    }

    public async UniTask<long> GetCookingTimer(UserData user)
    {
        using (UnityWebRequest request = new UnityWebRequest(BaseURL + $"cooking/{user.userID}", "GET"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return -1;
            }

            if (long.TryParse(request.downloadHandler.text, out long duration))
            {
                return duration;
            }

            return -1;
        }
    }

    public async UniTask<TimerStatisticData> GetStatistics(UserData user, string period)
    {
        string url = BaseURL + $"statistics/{UnityWebRequest.EscapeURL(user.userID)}" + $"?period={UnityWebRequest.EscapeURL(period)}";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            var operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            return JsonUtility.FromJson<TimerStatisticData>(request.downloadHandler.text);
        }
    }

    public async UniTask<long> GetAttendanceCount(UserData user, string period)
    {
        string url = BaseURL + $"attendance/{UnityWebRequest.EscapeURL(user.userID)}" + $"?period={UnityWebRequest.EscapeURL(period)}";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            var operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return -1;
            }

            if (long.TryParse(request.downloadHandler.text, out long count))
            {
                return count;
            }

            return -1;
        }
    }
}
