using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CollectablesManager : MonoBehaviour
{
    [SerializeField] private Text FruitTextCounter;
    public int fruits = 0;
    private int savedFruits;

    void Start()
    {
        //0 Fruits collected at start
        fruits = 0;
        savedFruits = 0;
    }

    public void AddFruits(int n)
    {
        //Increments fruit counter when player touches a fruit
        fruits += n;
        FruitTextCounter.text = ("Fruits: " + fruits.ToString());
    }

    public void SaveFruits()
    {
        //Saves the current fruit count so it continues across levels
        savedFruits = fruits;
    }

    public void LoadFruits()
    {
        //Sets fruit counter to the number of fruits at the end of the last level when a new level is loaded
        fruits = savedFruits;
    }

    //Calls LoadFruits() function when a new level is loaded
    void OnScreenLoaded(Scene scene, LoadSceneMode mode)
    {
        LoadFruits();
    }

    //Keeps track of when a new scene is loaded
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    //Keeps track of when a level ends
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    //Resets fruit counter and its text at the start of level 1
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 1)
        {
            fruits = 0;
            savedFruits = 0;
            FruitTextCounter.text = ("Fruits: " + fruits.ToString());
        }
    }
}
