using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class FriendAPI : MonoBehaviour
{
    private const string BaseURL = "http://localhost:8080/api/friend/";

    public async UniTask<long> SendFriendRequest(string userID, string friendID)
    {
        string url = BaseURL + "request?userID=" + UnityWebRequest.EscapeURL(userID) + "&friendID=" + UnityWebRequest.EscapeURL(friendID);

        return await SendStatusRequest(url, "POST");
    }

    public async UniTask<List<FriendData>> GetFriendRequestList(string userID)
    {
        string url = BaseURL + "requests/" + UnityWebRequest.EscapeURL(userID);
        return await SendFriendListRequest(url);
    }

    public async UniTask<List<FriendData>> GetSentFriendRequestList(string userID)
    {
        string url = BaseURL + "sent-requests/" + UnityWebRequest.EscapeURL(userID);
        return await SendFriendListRequest(url);
    }

    public async UniTask<List<FriendData>> GetFriendList(string userID)
    {
        string url = BaseURL + "list/" + UnityWebRequest.EscapeURL(userID);
        return await SendFriendListRequest(url);
    }

    public async UniTask<long> DeleteFriend(string userID, string friendID)
    {
        string url = BaseURL + "delete?userID=" + UnityWebRequest.EscapeURL(userID) + "&friendID=" + UnityWebRequest.EscapeURL(friendID);

        return await SendStatusRequest(url, "DELETE");
    }

    public async UniTask<long> RespondFriendRequest(string userID, string friendID, bool accept)
    {
        string url = BaseURL + "respond?userID=" + UnityWebRequest.EscapeURL(userID) + "&friendID=" + UnityWebRequest.EscapeURL(friendID) + "&accept=" + accept.ToString().ToLower();

        return await SendStatusRequest(url, "POST");
    }

    private async UniTask<long> SendStatusRequest(string url, string method)
    {
        using (UnityWebRequest request = new UnityWebRequest(url, method))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone);

            return request.responseCode;
        }
    }

    private async UniTask<List<FriendData>> SendFriendListRequest(string url)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            await UniTask.WaitUntil(() => operation.isDone);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            string jsonResponse = request.downloadHandler.text;
            string wrappedJson = "{\"items\":" + jsonResponse + "}";

            FriendDataList result = JsonUtility.FromJson<FriendDataList>(wrappedJson);

            return new List<FriendData>(result.items);
        }
    }
}
