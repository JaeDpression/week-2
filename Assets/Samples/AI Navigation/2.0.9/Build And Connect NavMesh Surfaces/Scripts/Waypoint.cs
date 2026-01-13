using UnityEngine;
using UnityEngine.AI;
public class Waypoint : MonoBehaviour
{
    public Transform[] waypoints;
    public float switchdistance = 1.0f;

    private NavMeshAgent agent;
    private int currentPointIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoBraking = false;
        GoToNextPoint();
    }

    // Update is called once per frame
    void Update()
    {
        if (waypoints.Length == 0) return;
        if (!agent.pathPending && agent.remainingDistance < switchdistance)
        {
            GoToNextPoint();

        }

    }
    void GoToNextPoint()
    {
        if (waypoints.Length == 0) return;
        agent.SetDestination(waypoints[currentPointIndex].position);
        currentPointIndex = (currentPointIndex + 1) % waypoints.Length;
    }
}