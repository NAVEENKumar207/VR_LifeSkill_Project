using UnityEngine;

public class PhoneLook : MonoBehaviour
{
    public float sensitivity = 5f;   // lower value = slower movement

    void Start()
    {
        Input.gyro.enabled = true;
    }

    void Update()
    {
        float rotX = Input.gyro.rotationRateUnbiased.x;
        float rotY = Input.gyro.rotationRateUnbiased.y;

        transform.Rotate(-rotX * sensitivity, -rotY * sensitivity, 0);
    }
}