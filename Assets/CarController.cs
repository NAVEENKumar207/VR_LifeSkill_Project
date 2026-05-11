using UnityEngine;

public class CarController : MonoBehaviour
{
    public CarMove carLeft;
    public CarMove carRight;

    public float slowSpeed = 2f;   // slow motion speed

    // Called by CORRECT button
    public void SlowDownCars()
    {
        if (carLeft != null)
            carLeft.speed = slowSpeed;

        if (carRight != null)
            carRight.speed = slowSpeed;
    }

    // Optional: reset later
    public void ResetCars(float normalSpeed)
    {
        if (carLeft != null)
            carLeft.speed = normalSpeed;

        if (carRight != null)
            carRight.speed = normalSpeed;
    }
}
