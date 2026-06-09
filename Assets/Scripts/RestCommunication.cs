using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class RestCommunication : MonoBehaviour
{

    [System.Serializable]
    private class ServerResponse
    {
        public string power;
        public string temp;
        public string timestamp;
    }

    public static IEnumerator SendGetRequest(string url, System.Action<string, string, string> action)
    {

        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                ServerResponse response = JsonUtility.FromJson<ServerResponse>(www.downloadHandler.text);
                action(response.power, response.temp, response.timestamp);
            }
        }
    }

    public static IEnumerator SendPostRequest(string url, string json)
    {
        UnityWebRequest www = UnityWebRequest.Post(url, json, "application/json");
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(www.error);
        }
    }
}
