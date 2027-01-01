using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistentUI : MonoBehaviour
{
    private void Awake()
    {
        //Gets an array of persistent UI game objects
        GameObject[] objs = GameObject.FindGameObjectsWithTag("PersistentUI");

        //Deletes any new ones that have been created
        if (objs.Length > 1)
        {
            Destroy(gameObject);
        }

        //Ensures the UI is carried over to the next scene
        DontDestroyOnLoad(gameObject);
    }
}
