using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    //Creates a list of waypoints to follow, serialized field so can be changed in the Unity editor
    [SerializeField] private GameObject[] waypoints;
    //Int variable for current waypoint index being moved towards from the list of waypoints
    private int currentWaypointIndex = 0;

    //Float value for speed of moving game object
    [SerializeField] private float speed = 2f;

    //Public because they need to be accessed in the editor
    //Current waypoint game object
    public GameObject[] Waypoints => waypoints;
    //Current waypoint index (corresponds to list of waypoints)
    public int CurrentWaypointIndex => currentWaypointIndex;

    private void Update()
    {
        //Checks distance between moving game object and waypoint
        if (Vector2.Distance(waypoints[currentWaypointIndex].transform.position, transform.position) < 0.1f)
        {
            //Increments currentWaypointIndex by 1 when very close to waypoint
            currentWaypointIndex++;
            //Reverts index to 0 if index exceeds size of list
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = 0;
            }
        }
        // Moves the game object each frame
        // Time.deltaTime makes speed move from clock not frame rate
        transform.position = Vector2.MoveTowards(transform.position, waypoints[currentWaypointIndex].transform.position, Time.deltaTime * speed);
    }
}
