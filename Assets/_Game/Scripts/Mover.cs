using UnityEngine;

public class Mover : MonoBehaviour
{
    public Vector3 offset;
    public float speed = 1f;
    public bool isMove = false;
    
    private Vector3 targetPosition;
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
        targetPosition = originalPosition + offset;
    }

    // Update is called once per frame
    void Update()
    {
        if(isMove == true)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }

    }

    public void Move()
    {
        targetPosition = originalPosition + offset;
        isMove = true;

    }
    public void MoveBack()
    {
        targetPosition = originalPosition;
        isMove = true;
    }

    public void StopMove()
    {
        isMove = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 previewPosition = Application.isPlaying? targetPosition : transform.position + offset;
        Gizmos.DrawSphere(previewPosition, 0.2f);
        Gizmos.DrawLine(transform.position, previewPosition);

    }

}
