using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    //Rotate speed set in editor
    [SerializeField] private float speed = 2f;


    private void Update()
    {
        //Rotates game object at speed set in editor
        //Not affected by frame rate as it is multiplied by Time.deltaTime
        transform.Rotate(0, 0, 360 * speed * Time.deltaTime);
    }
}
