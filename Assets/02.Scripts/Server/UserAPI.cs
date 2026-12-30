using Cysharp.Threading.Tasks;
using System;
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

            if (request.responseCode >= 200 && request.responseCode < 300)
            {
                UserData response = JsonUtility.FromJson<UserData>(request.downloadHandler.text);

                user.nickname = response.nickname;
                user.token = response.token;

                PlayerPrefs.SetString("JWT_TOKEN", response.token);
                PlayerPrefs.Save();
            }

            return request.responseCode;
        }
    }

    public async UniTask<bool> AutoLogin(UserData user)
    {
        string token = PlayerPrefs.GetString("JWT_TOKEN", "");

        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        string json = JsonUtility.ToJson(new AutoLoginData{ token = token });

        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(BaseURL + "auto-login", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success || request.responseCode < 200 || request.responseCode >= 300)
            {
                return false;
            }

            UserData response = JsonUtility.FromJson<UserData>(request.downloadHandler.text);

            user.userID = response.userID;
            user.nickname = response.nickname;
            user.token = response.token;

            return true;
        }
    }

    public async UniTask<string> GetProfile(UserData user)
    {
        string url = BaseURL + "profile/" + UnityWebRequest.EscapeURL(user.userID);

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            var operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            string profile = request.downloadHandler.text;

            return string.IsNullOrWhiteSpace(profile) ? null : profile;
        }
    }

    public async UniTask<long> UpdateUser(UserData user, string nickname)
    {
        string url = BaseURL + UnityWebRequest.EscapeURL(user.userID) + "?nickname=" + UnityWebRequest.EscapeURL(nickname);

        using (UnityWebRequest request = new UnityWebRequest(url, "PUT"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            await request.SendWebRequest().ToUniTask();

            return request.responseCode;
        }
    }

    public async UniTask<long> UpdateProfile(UserData user, string profile)
    {
        string url = BaseURL + "profile/" + UnityWebRequest.EscapeURL(user.userID) + "?profile=" + UnityWebRequest.EscapeURL(profile);

        using (UnityWebRequest request = new UnityWebRequest(url, "PUT"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            await request.SendWebRequest().ToUniTask();

            return request.responseCode;
        }
    }

    public async UniTask<string> CreateLocationSession()
    {
        using (UnityWebRequest request = new UnityWebRequest("http://localhost:8080/api/location/session", "POST"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            await request.SendWebRequest().ToUniTask();

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            LocationSessionData data = JsonUtility.FromJson<LocationSessionData>(request.downloadHandler.text);

            return data?.token;
        }
    }

    public async UniTask<LocationData> WaitForLocation(string token)
    {
        string url = "http://localhost:8080/api/location/" + UnityWebRequest.EscapeURL(token);

        DateTime startTime = DateTime.UtcNow;

        while ((DateTime.UtcNow - startTime).TotalSeconds < 60)
        {
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                await request.SendWebRequest().ToUniTask();

                if (request.responseCode == 200 && request.result == UnityWebRequest.Result.Success)
                {
                    return JsonUtility.FromJson<LocationData>(request.downloadHandler.text);
                }

                if (request.responseCode == 202)
                {
                    await UniTask.Delay(1000);
                    continue;
                }

                return null;
            }
        }

        return null;
    }

    public async UniTask<long> UpdateLocation(UserData user)
    {
        string url = BaseURL + UnityWebRequest.EscapeURL(user.userID) + "/location" + "?latitude=" + user.latitude + "&longitude=" + user.longitude;

        using (UnityWebRequest request = new UnityWebRequest(url, "PUT"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            await request.SendWebRequest().ToUniTask();

            return request.responseCode;
        }
    }
}