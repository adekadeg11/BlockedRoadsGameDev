using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    public enum PathType
    {
        Loop,
        ReverseWhenComplete
    }

    public Transform[] waypoints; // Array of waypoints that define the path
    public PathType pathType = PathType.Loop; // Type of path behavior

    private int direction = 1; // Direction of movement along the path
    int index;

    public Vector3 GetCurrentWaypoint()
    {
        return waypoints[index].position; // Return the position of the current waypoint
    }

    public Vector3 GetNextWaypoint()
    {
        if (waypoints.Length == 0) return transform.position;

        index = GetNextWaypointIndex();
        Vector3 nextWaypoint = waypoints[index].position; // Get the position of the next waypoint

        return nextWaypoint;
    }

    private int GetNextWaypointIndex()
    {
        index += direction; // Update the index based on the current direction

        if (pathType == PathType.Loop)
        {
            index %= waypoints.Length; // Loop back to the start if the end is reached
        }
        else if (pathType == PathType.ReverseWhenComplete)
        {
            if (index >= waypoints.Length || index < 0)
            {
                direction *= -1; // Reverse direction when reaching the end or start
                index += direction * 2; // Adjust index after reversing
            }
        }

        return index; // Return the updated index
    }
    
    public int CurrentIndex => index;
    public Vector3 GetWaypointAtIndex(int i) => waypoints[Mathf.Clamp(i, 0, waypoints.Length-1)].position;
    public void ResetIndices(){ index = 0; direction = 1; }


    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = Color.white; // Set the color for the gizmos


        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position); // Draw a line between consecutive waypoints
        }

        if (pathType == PathType.Loop)
        {
            // Draw a line from the last waypoint back to the first waypoint for looping paths
            Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
        }

        Gizmos.color = Color.red; // Change color for waypoints
        foreach (Transform waypoint in waypoints)
        {
            Gizmos.DrawSphere(waypoint.position, 0.2f); // Draw a sphere at each waypoint

        }
    }
    // Start is called before the first frame update
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
