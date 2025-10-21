using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;

    public Transform target;
    public Transform[] waypoints;

    public int currentWaypointIndex = 0;

    public float stoppingDistance;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        SetWaypoint();
    }

    void SetWaypoint()
    {
        currentWaypointIndex = currentWaypointIndex + 1;
        if (currentWaypointIndex >= waypoints.Length) 
        { 
            currentWaypointIndex = 0; 
        }
        agent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    void Update()
    {
        if (agent.remainingDistance > stoppingDistance)
        {      
            animator.SetFloat("Vert", 1.0f);
            animator.SetFloat("State", 0.5f);
        }
        else
        {
            animator.SetFloat("Vert", 0.0f);
            animator.SetFloat("State", 0.0f);
            SetWaypoint();
        }

    }
}
