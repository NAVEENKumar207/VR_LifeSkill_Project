using UnityEngine;

public class ChildMove : MonoBehaviour
{
    public float speed = 2f;
    public float startX;
    public float endX;

    bool isCrossing = false;

    public void StartCrossing()
    {
        isCrossing = true;
    }

    void Update()
    {
        if (!isCrossing) return;

        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;

        if (pos.x >= endX)
        {
            isCrossing = false;
        }
    }

    public void ResetChild()
    {
        Vector3 pos = transform.position;
        pos.x = startX;
        transform.position = pos;
    }
}
