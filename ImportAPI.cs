using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//Allows JSON parsing
using UnityEngine.Networking;
//Allows text to be changed
using UnityEngine.UI;

public class ImportAPI : MonoBehaviour
{
    //Text for quote and author to be written to added in Unity editor
    [SerializeField] private Text quoteText;
    //API URL to be used
    private const string API_URL = "https://zenquotes.io/api/random";
    //Array of default quotes to be used if API request fails
    private string[] defaultQuotes = {"Have a great day!", "Well played!", "Play again soon!"};

    void Start()
    {
        StartCoroutine(FetchQuote());
    }

    private IEnumerator FetchQuote()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(API_URL))
        {
            //Requests quote
            yield return webRequest.SendWebRequest();

            //If API request fails, a random quote from defaultQuotes array is used instead
            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                quoteText.text = defaultQuotes[Random.Range(0, defaultQuotes.Length)];
            }
            else
            {
                //JSON parsing

                //Gets response
                string jsonResponse = webRequest.downloadHandler.text;
                //Gets quote part
                string quote = jsonResponse.Split(new[] { "\"q\":\"" }, System.StringSplitOptions.None)[1].Split('\"')[0];
                //Gets author part
                string author = jsonResponse.Split(new[] { "\"a\":\"" }, System.StringSplitOptions.None)[1].Split('\"')[0];
                //Concatenates author and quote with space and outputs to the quoteText
                quoteText.text = quote + " - " + author;
            }
        }
    }
}
