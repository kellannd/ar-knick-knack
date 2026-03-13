using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro;
using Vuforia;

public class weatherGr : MonoBehaviour
{
     public GameObject weatherTextObject;

    //  public Transform target;

    // public GameObject model1; // Front-side model
    // public GameObject model2;
    // private bool isFlipped = false;

    // add your personal API key after APPID= and before &units=
    // current lat and lon are for UC
    string url_gr = "https://api.openweathermap.org/data/2.5/weather?lat=37.9838&lon=23.7275&APPID=$APIKEY&units=imperial";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // if (isFlipped)
        // {
        //     model1.SetActive(false);
        //     model2.SetActive(true);
        // }
        // else
        // {
        //     model1.SetActive(true);
        //     model2.SetActive(false);
        // }

        // wait a couple seconds to start and then refresh every 900 seconds

       InvokeRepeating("GetDataFromWeb", 2f, 900f);
    }

    void Update()
    {
        // if (target.localEulerAngles.z > 90 && target.localEulerAngles.z < 270)
        // {
        //     if (!isFlipped)
        //     {
        //         model1.SetActive(false);
        //         model2.SetActive(true);
        //         isFlipped = true;
        //     }
        // }
        // else
        // {
        //     if (isFlipped)
        //     {
        //         model1.SetActive(true);
        //         model2.SetActive(false);
        //         isFlipped = false;
        //     }
        // }
    }

     void GetDataFromWeb()
   {

        StartCoroutine(GetRequest(url_gr));
        // if (isFlipped)
        // {
        //     StartCoroutine(GetRequest(url_gr));
        // } else
        // {
        //     StartCoroutine(GetRequest(url_th));
        // }

   }

    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();


            if (webRequest.result ==  UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(": Error: " + webRequest.error);
            }
            else
            {
                // print out the weather data to make sure it makes sense
                Debug.Log(":\nReceived: " + webRequest.downloadHandler.text);

                // this code will NOT fail gracefully, so make sure you have
                // your API key before running or you will get an error

            	// grab the current temperature and simplify it if needed
            	int startTemp = webRequest.downloadHandler.text.IndexOf("temp",0);
            	int endTemp = webRequest.downloadHandler.text.IndexOf(",",startTemp);
				double tempF = float.Parse(webRequest.downloadHandler.text.Substring(startTemp+6, (endTemp-startTemp-6)));
				int easyTempF = Mathf.RoundToInt((float)tempF);
                Debug.Log ("integer temperature is " + easyTempF.ToString());
                int startConditions = webRequest.downloadHandler.text.IndexOf("main",0);
                int endConditions = webRequest.downloadHandler.text.IndexOf(",",startConditions);
                string conditions = webRequest.downloadHandler.text.Substring(startConditions+7, (endConditions-startConditions-8));
                Debug.Log(conditions);

                weatherTextObject.GetComponent<TextMeshPro>().text = "" + easyTempF.ToString() + "°F\n" + conditions;
            }
        }
    }


    // Update is called once per frame
}
