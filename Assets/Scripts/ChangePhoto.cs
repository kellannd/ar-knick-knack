using UnityEngine;

public class ChangePhoto : MonoBehaviour
{
    public Transform target;

    public GameObject model1; // Front-side model
    public GameObject model2;
    private bool isFlipped = false;
    void Start()
    {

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
                Debug.Log(isFlipped);
            }
        }
        else
        {
            if (isFlipped)
            {
                model1.SetActive(true);
                model2.SetActive(false);
                isFlipped = false;
                Debug.Log(isFlipped);
            }
        }
    }
}
