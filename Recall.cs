using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recall : MonoBehaviour
{
    //Stacks for corresponding X and Y values of recall points
    private Stack<float> stackX = new Stack<float>();
    private Stack<float> stackY = new Stack<float>();
    //Box collider for checking if the player is on the ground
    private BoxCollider2D coll;
    //Allows ground to be the layer to be checked
    [SerializeField] private LayerMask ground;

    //Allows Rigidbody2D of player to be input in the editor
    [SerializeField] private Rigidbody2D rb;
    //Inserts audio sources for recall and setting recall in the editor
    [SerializeField] private AudioSource spawnSet;
    [SerializeField] private AudioSource recall;

    private void Start()
    {
        //Gets box collider of player
        coll = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        //Recall point only triggered if the player is on the ground
        if (Input.GetButtonDown("SetSpawn") && IsGrounded())
        {
            //Plays recall point set sound effect
            spawnSet.Play();
            //Pushes X and Y coordinates of recall position onto corresponding stacks
            stackX.Push(transform.position.x);
            stackY.Push(transform.position.y);
        }

        //Recall only occurs if the X and Y stacks are empty
        if (Input.GetButtonDown("Recall") && stackX.Count != 0 && stackY.Count != 0)
        {
            //Plays recall sound effect
            recall.Play();
            //Pops X and Y values of player from corresponding stacks and changes player position to these
            rb.MovePosition(new Vector3(stackX.Pop(), stackY.Pop(), transform.position.z));
        }
    }

    private bool IsGrounded()
    {
        //Box colliders
        //Creates box cast around player collider box to check if player is on the ground/ near walls
        //Used so player can only jump on ground, not above ground or by walls
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f, ground);
    }
}
