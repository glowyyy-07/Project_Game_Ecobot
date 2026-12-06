
using UnityEngine;

public class BrokenPatrolDroneController : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private Transform[] patrolPoints;

    [SerializeField] private float patrolSpeed = 2f;

    [SerializeField] private float waitAtPoint = 0.5f;

    private int currentPointIndex = 0;
    private float waitTimer = 0f;
    private bool isWaiting;

    private void Update()
    {
        Patrol();
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length < 2)
            return;

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
                isWaiting = false;

            return;
        }

        Transform targetPoint = patrolPoints[currentPointIndex];

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPoint.position,
            patrolSpeed * Time.deltaTime
        );

        float distance = Vector2.Distance(
            transform.position,
            targetPoint.position
        );

        if (distance < 0.02f)
        {
            transform.position = targetPoint.position;

            MoveToNextPoint();

            isWaiting = true;
            waitTimer = waitAtPoint;
        }
    }

    private void MoveToNextPoint()
    {
        currentPointIndex++;

        if (currentPointIndex >= patrolPoints.Length)
        {
            currentPointIndex = 0;
        }
    }
}
