using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//Imports Unity UI
using UnityEngine.UI;
//Imports SceneManagement from the Unity engine to allow us to check if game compelete screen is reached
using UnityEngine.SceneManagement;
using System;
//Allows writing to text files
using System.IO;

public class Timer : MonoBehaviour
{
    //Allow timer texts to be added in Unity editor
    //Total game time is public becuase it is continued throughout levels
    public Text timerText;
    [SerializeField] private Text localTimeText;
    [SerializeField] private Text arrayText;

    //Float values for time
    private float currentTime = 0f;
    private float localTime = 0f;

    //Bools to show if the level has been completed or skipped
    private bool TimeEnd = false;
    private bool skipped = false;

    //References to finish script and pause menu script
    public Finish finishScript;
    public PauseMenu pauseMenu;

    //Array for times to complete each level
    private float[] times = new float[5];
    //Array of times to be sorted by merge sort
    private float [] sortedTimes = new float[5];
    //Bool to show if time is saved to times array
    private bool written = false;
    //Bool to show if text file has been written to
    private bool fileWritten = false;

    private void Update()
    {
        

        //Writes times to Timer text file and resets timer when the last level is completed
        if ((SceneManager.GetActiveScene().buildIndex) == (SceneManager.sceneCountInBuildSettings - 1))
        {
            SaveTimesToFile();

            //Resets local and global timers to 0f in case the game is restarted
            currentTime = 0f;
            localTime = 0f;
        }
        else
        {
            //Resets fileWritten bool when game is restarted from end screen
            fileWritten = false;
            //Gets boolean values for the finish being triggered or the level being skipped
            TimeEnd = Finish.levelCompleted;
            skipped = PauseMenu.levelSkipped;

            //Only increments if level is not complete and level has not been skipped
            if (!TimeEnd && !skipped)
            {
                IncrementTime();
                written = false;
            }
            else
            {
                TimeToArray();
                //Resets local timer to 0.00 aftfer level is completed/skipped
                localTime = 0f;
                localTimeText.text = localTime.ToString("0.00");
            }

        }

    }

    private void SaveTimesToFile()
    {
        //fileWritten bool ensures file is only appended to once per game completion
        if (!fileWritten)
        {
            //Adds line
            File.AppendAllText("C:\\Users\\james\\Desktop\\Times.txt", "****************************************************************************************************" + Environment.NewLine);
            //Appends todays date
            File.AppendAllText("C:\\Users\\james\\Desktop\\Times.txt", DateTime.Today.ToShortDateString() + Environment.NewLine);

            //Appends each level number and time by iterating with a for loop
            for (int i = 0; i < 5; i++)
            {
                File.AppendAllText("C:\\Users\\james\\Desktop\\Times.txt", "Level " + (i + 1).ToString() + ":   " + times[i].ToString() + Environment.NewLine);
            }

            //Appends total (global) time
            File.AppendAllText("C:\\Users\\james\\Desktop\\Times.txt", "Total time:   " + currentTime.ToString() + Environment.NewLine);
            //Appends array of times 1-5 respectively
            File.AppendAllText("C:\\Users\\james\\Desktop\\Times.txt", "Times for levels 1-5 respectively:   " + string.Join(", ", times) + Environment.NewLine);
            //Performs a merge sort on the times array
            sortedTimes = MergeSort(times);
            //Appends times for levels 1-5 in order from shortest to longest
            File.AppendAllText("C:\\Users\\james\\Desktop\\Times.txt", "Times sorted by shortest to longest:   " + string.Join(", ", sortedTimes) + Environment.NewLine);
            //Adds line
            File.AppendAllText("C:\\Users\\james\\Desktop\\Times.txt", "****************************************************************************************************" + Environment.NewLine);
            //Ensures file is not appended to again
            fileWritten = true;
        }
    }
    private void IncrementTime()
    {
        //Increments global timer with change in time since last frame
        currentTime += Time.deltaTime;
        //Updates global timer text to 2 decimal places
        timerText.text = currentTime.ToString("0.00");

        //Increments local timer with change in time since last frame
        localTime += Time.deltaTime;
        //Updates local timer text to 2 decimal places
        localTimeText.text = localTime.ToString("0.00");
    }

    private void TimeToArray()
    {
        if (!written)
        {
            //Saves local time for level to times array
            int levelIndex = SceneManager.GetActiveScene().buildIndex - 1;

            if (levelIndex >= 0 && levelIndex < times.Length)
            {
                times[levelIndex] = localTime;
                arrayText.text = string.Join(", ", times);
                written = true;
            }
        }
    }


    //Merge sort function
    private static float[] MergeSort(float[] array)
    {
        //Checks if array is just 1 element long or empty
        if (array.Length <= 1)
        {
            return array;
        }

        //Calculates mid point
        int midPoint = array.Length / 2;

        //Creates left and right half arrays
        float[] left = new float[midPoint];
        float[] right = new float[array.Length - midPoint];

        //Populates left and right arrays with respective contents from array
        Array.Copy(array, 0, left, 0, midPoint);
        Array.Copy(array, midPoint, right, 0, array.Length - midPoint);

        //Recursively sort left and right halves until the array is completely sorted
        left = MergeSort(left);
        right = MergeSort(right);

        //Sort left and right halves using Merge function and return sorted array
        return Merge(left, right);
    }

    //Merges two arrays
    private static float[] Merge(float[] left, float[] right)
    {
        float[] result = new float[left.Length + right.Length];

        //Position in left array
        int i = 0;
        //Position in right array
        int j = 0;
        //Position in "array" array
        int k = 0;

        //Compare elements from the left and right arrays and merge them in sorted order
        while (i < left.Length && j < right.Length)
        {
            //Comparison
            if (left[i] <= right[j])
            {
                //If left array value is smaller, it is written to "array" array
                result[k++] = left[i++];
            }
            else
            {
                //If right array value is smaller, it is written to "array" array
                result[k++] = right[j++];
            }
        }

        //Copy any remaining elements from the left array to "array"
        while (i < left.Length)
        {
            result[k++] = left[i++];
        }

        //Copy any remaining elements from the right array to "array"
        while (j < right.Length)
        {
            result[k++] = right[j++];
        }

        //Returns 1 sorted array
        return result;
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

    //Triggers ResetTimesArray(), local and global times at the start of level 1 in case game is restarted
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 1)
        {
            ResetTimesArray();
            localTime = 0f;
            currentTime = 0f;
        }
    }

    //Resets times array to 0, 0, 0, 0, 0
    private void ResetTimesArray()
    {
        //Iterates through the loop, reseting each element to 0f
        for (int i = 0; i < times.Length; i++)
        {
            times[i] = 0f;
        }
        arrayText.text = string.Join(", ", times);
    }


}
