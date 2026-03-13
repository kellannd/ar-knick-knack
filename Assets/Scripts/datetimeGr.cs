using System;
using UnityEngine;
using TMPro;
using Vuforia;

public class datetimeGr : MonoBehaviour
{
    public GameObject dateTimeObject;
    // public Transform target;

    // public GameObject model1; // Front-side model
    // public GameObject model2;
    // private bool isFlipped = false;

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

        InvokeRepeating("getDateTime", 1f, 30f);
    }

    // Update is called once per frame
    void Update()
    {
        // if (target.localEulerAngles.z > 90 && target.localEulerAngles.z < 270)
        // {
        //     if (!isFlipped)
        //     {
        //         model1.SetActive(false);
        //         model2.SetActive(true);
        //         isFlipped = true;
        //         Debug.Log(isFlipped);
        //     }
        // }
        // else
        // {
        //     if (isFlipped)
        //     {
        //         model1.SetActive(true);
        //         model2.SetActive(false);
        //         isFlipped = false;
        //         Debug.Log(isFlipped);
        //     }
        // }
    }

    void getDateTime()
    {
        DateTime utcTime = DateTime.UtcNow;

        TimeZoneInfo ictZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");

        DateTime ictTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, ictZone);

        dateTimeObject.GetComponent<TextMeshPro>().text = "" + ictTime.ToString("MM/dd/yyyy") + "\n" + ictTime.ToString("hh:mm tt");

        // if (isFlipped)
        // {
        //     DateTime utcTime = DateTime.UtcNow;

        // TimeZoneInfo eestZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");

        // DateTime eestTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, eestZone);

        // dateTimeObject.GetComponent<TextMeshPro>().text = "" + eestTime.ToString("MM/dd/yyyy") + "\n" + eestTime.ToString("hh:mm tt");
        // } else
        // {
        //     DateTime utcTime = DateTime.UtcNow;

        // TimeZoneInfo ictZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

        // DateTime ictTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, ictZone);

        // dateTimeObject.GetComponent<TextMeshPro>().text = "" + ictTime.ToString("MM/dd/yyyy") + "\n" + ictTime.ToString("hh:mm tt");
        // }
    }
}
