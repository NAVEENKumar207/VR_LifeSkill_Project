using UnityEngine;

public class CarMove : MonoBehaviour
{
    public float speed = 10f;
    public float startZ;
    public float endZ;

    public bool moveForward = true;
    public bool canMove = true;

    public bool allowHitStop = false;
    public float stopAtZ = 5f;

    float length;

    void Start()
    {
        length = Mathf.Abs(endZ - startZ);
    }

    void Update()
    {
        if (!canMove) return;

        float dir = moveForward ? 1f : -1f;

        Vector3 pos = transform.position;
        pos.z += dir * speed * Time.deltaTime;

        // looping
        if (pos.z > endZ) pos.z -= length;
        else if (pos.z < startZ) pos.z += length;

        transform.position = pos;

        // Stop only when wrong button triggered
        if (allowHitStop && moveForward && transform.position.z >= stopAtZ)
        {
            StopCar();
        }
    }

    public void StopCar()
    {
        canMove = false;
    }

    public void StartCar()
    {
        canMove = true;
    }

    // CALL THIS FROM WRONG BUTTON (Car Right Only)
    public void EnableHitStop()
    {
        allowHitStop = true;
    }
}