using UnityEngine;
using Vuforia;

public class location : MonoBehaviour
{
    public GameObject locationObject;
    public Transform target;

    public GameObject model1; // Front-side model
    public GameObject model2;
    private bool isFlipped = false;
    void Start()
    {
        if (target.localEulerAngles.z > 90 && target.localEulerAngles.z < 270)
        {
            if (!isFlipped)
            {
                model1.SetActive(false);
                model2.SetActive(true);
                isFlipped = true;
            }
        }
        else
        {
            if (isFlipped)
            {
                model1.SetActive(true);
                model2.SetActive(false);
                isFlipped = false;
            }
        }
        Debug.Log(isFlipped);
    }

    // Update is called once per frame
    void Update()
    {
        if (target.localEulerAngles.z > 90 && target.localEulerAngles.z < 270)
        {
            if (!isFlipped)
            {
                model1.SetActive(false);
                model2.SetActive(true);
                isFlipped = true;
            }
        }
        else
        {
            if (isFlipped)
            {
                model1.SetActive(true);
                model2.SetActive(false);
                isFlipped = false;
            }
        }
    }
}
