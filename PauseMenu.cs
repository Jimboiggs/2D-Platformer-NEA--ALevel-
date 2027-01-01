using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    //Booleans for if the game is paused or the level is skipped
    public static bool gameIsPaused = false;
    public static bool levelSkipped = false;
    //Reference to pause menu UI
    public GameObject pauseMenuUI;

    void Update()
    {
        //Toggles pause menu using escape key
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton7))
        {
            if (gameIsPaused)
            {
                Resume();
            }

            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        //Reverts levelSkipped to false in case this function has been called from the skip level function
        levelSkipped = false;
        //Disables UI
        pauseMenuUI.SetActive(false);
        //Returns time scale to normal so the game can be played
        Time.timeScale = 1f;
        //Bool indicates game is no longer paused
        gameIsPaused = false;
    }

    void Pause()
    {
        //Inverse of resume
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        gameIsPaused = true;
    }

    public void LoadMenu()
    {
        //Normal time scale set
        Time.timeScale = 1f;
        //Returns to start menu scene
        SceneManager.LoadScene(0);
        //Unpause the game
        Resume();
    }

    public void QuitGame()
    {
        //Quits game completely
        Application.Quit();
    }

    public void SkipLevel()
    {
        //Bool shows level has been skipped
        levelSkipped = true;
        //Loads the level of the next build index
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        //Resumes level with Resume() function
        Resume();
    }
}
