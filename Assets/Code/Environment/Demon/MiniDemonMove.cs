using UnityEngine;

public class MiniDemonMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;

    private Vector3 target;
    private bool moving;

    public void MoveTo(Vector3 targetPos)
    {
        target = targetPos;
        moving = true;
    }

    void Update()
    {
        if (!moving) return;

        transform.position = Vector3.MoveTowards(
            transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.01f)
            moving = false;   // angekommen
    }
}