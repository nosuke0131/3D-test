using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{
    public void GOgame() 
    {
        SceneManager.LoadScene("MainScene");
    }

    public void GameOver()
    {
        SceneManager.LoadScene("Start");
    }

    public void HowtoHse()
    {
        SceneManager.LoadScene("USeScene");
    }
}
