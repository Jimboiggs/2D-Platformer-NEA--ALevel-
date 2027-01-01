using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swing : MonoBehaviour
{
    //Rate of rotation in degrees per second
    [SerializeField] private float degreesPerSecond = 180f;
    //Wait time in seconds
    [SerializeField] private float waitTime = 1f;
    //Bool to dictate clockwise start
    [SerializeField] private bool clockwise = true;
    //Scale to be applied to rotation to make it start clockwise/anticlockwise
    private float directionScale = 1f;
    //Float of time to wait before swinging starts
    [SerializeField] private float initialDelay = 0f;

    void Start()
    {
        //Positive rotation for clockwise
        if (clockwise)
        {
            directionScale = 1f;
        }
        //Negative rotation for anticlockwise
        else
        {
            directionScale = -1f;
        }
        //Starts rotating on first frame
        StartCoroutine(Rotate());
    }

    IEnumerator Rotate()
    {
        //Waits for initial delay so swings can be offset
        yield return new WaitForSeconds(initialDelay);
        //Always rotate while game is active
        while (true)
        {
            //Rotate 180 degrees clockwise in z axis
            yield return StartCoroutine(RotateByAngle(Vector3.forward, 180f * directionScale));
            

            //Waits for specified time
            yield return new WaitForSeconds(waitTime);

            //Rotate 180 degrees anticlockwise in z axis
            yield return StartCoroutine(RotateByAngle(Vector3.forward, -180f * directionScale));

            //Waits for specified time
            yield return new WaitForSeconds(waitTime);
        }
    }

    IEnumerator RotateByAngle(Vector3 axis, float angle)
    {
        //Targets position to specified angle
        float targetAngle = Mathf.Abs(angle);
        //Total angle rotated starts from 0
        float rotatedAngle = 0f;

        //Loop until the total rotated angle reaches the target angle
        while (rotatedAngle < targetAngle)
        {
            //Calculate rotation step based off speed and change in time so not affected by frame rate
            float step = degreesPerSecond * Time.deltaTime;
            
            //Checks if step exceeds target angle
            if (rotatedAngle + step > targetAngle)
            {
                //Avoids swing over-rotating
                step = targetAngle - rotatedAngle;
            }
            //Rotates angle by calculated step
            transform.Rotate(axis, Mathf.Sign(angle) * step);
            //Adds step to total angle rotated
            rotatedAngle += step;
            //Returns nothing
            yield return null;
        }
    }
}
