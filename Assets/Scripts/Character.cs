using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
// This script defines a basic Character class that can be used in a Unity game.

public class Character : MonoBehaviour
{
    [SerializeField] float waitTimeOnWayPoint = 1f; // Time to wait at each waypoint
    [SerializeField] Path path;

    NavMeshAgent agent; // Reference to the NavMeshAgent component
    
    float time = 0f; // Timer to track waiting time
    bool active = false;
    int startWaypointIndex = 0; 


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>(); // Get the NavMeshAgent component attached to this GameObject
    }
    // Start is called before the first frame update
    void Start()
    {
        GameManager.I.OnRun.AddListener(Begin);
        GameManager.I.OnReset.AddListener(ResetToStart);
    }

    public void Begin()
    {
        active = true;
        time = 0f;
        agent.isStopped = false;
        agent.destination = path.GetWaypointAtIndex(startWaypointIndex);
    }
    public void ResetToStart()
    {
        active = false;
        agent.isStopped = true;
        path.ResetIndices();
        transform.position = path.GetWaypointAtIndex(startWaypointIndex);
    }

    // Update is called once per frame
    void Update()
    {
        if (!active) return;
        if (!agent.pathPending) return;
        
        if (agent.remainingDistance <= 0.1f) // Check if the agent has reached the current waypoint
        {
            time += Time.deltaTime; // Increment the timer by the time since the last frame

            if (time >= waitTimeOnWayPoint) // If the wait time has been exceeded
            {
                time = 0f; // Reset the timer
                agent.destination = path.GetNextWaypoint(); // Update the agent's destination to the new waypoint

            }
        }
        
    }
}
