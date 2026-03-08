using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void GoToAnotherScene()
    {
        SceneManager.LoadScene("Scene 1");
    }

     public void Go()
    {
        SceneManager.LoadScene("Scene 2");
    }

    

    // Redémarre la scène actuelle
    public void RestartCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
