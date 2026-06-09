using UnityEngine;
using TMPro;
using System.Collections;

public class InductionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text serverURL;
    [SerializeField] private int uid = 123456789;
    [SerializeField] public TMP_Text Date;
    [SerializeField] public TMP_Text Temp;
    [SerializeField] public TMP_Text Power;

    public float currentPower = 0;
    public float currentTemp = 20f;

    public IEnumerator SendLoop()
    {
        string serverUrl = serverURL.text;
        serverUrl = serverUrl.Remove(serverUrl.Length - 1);

        while (true)
        {
            string json = "{\"uid\": \"" + uid + "\", \"power\": \"" + currentPower + "\", \"temp\": \"" + currentTemp.ToString("F1") + "\"}";
            yield return StartCoroutine(RestCommunication.SendPostRequest(serverUrl, json));
            yield return StartCoroutine(RestCommunication.SendGetRequest($"{serverUrl}?uid={uid}", UpdateReturnValueText));
            yield return new WaitForSeconds(1f);
        }
    }

    public void UpdateReturnValueText(string powerLevel, string temp, string date)
    {
        Temp.text = temp + " °C";
        Power.text = powerLevel;
        if (System.DateTime.TryParse(date, out System.DateTime parsedDate))
        {
            Date.text = parsedDate.ToLocalTime().ToString("dd MMM yyyy HH:mm:ss");
        }
        else
        {
            Date.text = date;
        }
    }

    public void StartLoop()
    {
        StopAllCoroutines();
        StartCoroutine(SendLoop());
    }
}
