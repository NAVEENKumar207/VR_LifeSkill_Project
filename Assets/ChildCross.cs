using UnityEngine;

public class ChildCross : MonoBehaviour
{
    public float crossSpeed = 2f;

    public bool canCross = false;

    float stopX = 3.4f;   // default (correct case)

    void Update()
    {
        if (!canCross) return;

        Vector3 p = transform.position;
        p.x += crossSpeed * Time.deltaTime;

        if (p.x >= stopX)
        {
            p.x = stopX;
            canCross = false;
        }

        transform.position = p;
    }

    // ✅ for correct button
    public void CrossSafe()
    {
        stopX = 3.4f;
        canCross = true;
    }

    // ❌ for wrong button
    public void CrossAndGetHit()
    {
        stopX = 2f;
        canCross = true;
    }

    public void StopCrossing()
    {
        canCross = false;
    }
}
