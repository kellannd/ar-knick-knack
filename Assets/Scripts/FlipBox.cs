using UnityEngine;
using Vuforia;

public class FlipBox : MonoBehaviour
{
    public Transform target;
    public GameObject model1; // Front-side model
    public GameObject model2;
    private bool isFlipped = false;

    void Start()
    {
        if (isFlipped)
        {
            model1.SetActive(false);
            model2.SetActive(true);
        }
        else
        {
            model1.SetActive(true);
            model2.SetActive(false);
        }
    }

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
