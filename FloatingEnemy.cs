using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingEnemy : MonoBehaviour
{
    //Values to change how the flyuing object moves
    [SerializeField] private float timeToMove = 1f;
    [SerializeField] private float swayMagnitude = 3f;
    //Gets Rigidbody2D of the player
    private Rigidbody2D rb;
    //Boolean is true if the game object has an increasing y value
    private bool movingUp = true;

    void Start()
    {
        //Gets Rigidbody2D of the game object
        rb = GetComponent<Rigidbody2D>();
        //Starts the swaying
        StartCoroutine(Sway());
    }

    private IEnumerator Sway()
    {
        //Always continues during the game
        while (true)
        {
            //Alternates between moving up and moving down
            if (movingUp)
            {
                rb.velocity = new Vector2(rb.velocity.x, swayMagnitude);
            }
            else
            {
                rb.velocity = new Vector2(rb.velocity.x, -swayMagnitude);
            }

            movingUp = !movingUp;

            //Waits for specified time before next movement
            yield return new WaitForSeconds(timeToMove);
        }
    }
}
