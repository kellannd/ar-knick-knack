using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BobbingMotion : MonoBehaviour
{
    public float speed = 0.1f;
    public float height = 0.2f;
    public float smoothSpeed = 5f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // float newY = startPosition.y + Mathf.Sin(Time.time * speed) * height;
        float newY = Mathf.PingPong(Time.time * speed, height);
        // transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        Vector3 targetPosition = startPosition + new Vector3(0f, newY, 0f);

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * smoothSpeed
        );
    }
}
