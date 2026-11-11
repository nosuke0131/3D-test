using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UseImageManeger : MonoBehaviour
{
    public Sprite[] Use;
    public Image image;
    int number = 0;
    void Start()
    {
       // image = GetComponent<Image>();
        image.sprite = Use[0];
    }

    public void next()
    {
        number++;
        if (number > 4)
        {
            number = 0; SceneManager.LoadScene("Start");
        }
        else { image.sprite = Use[number]; }
    }
    public void Back()
    {
        number--;
        if (number < 0) number = 0;
        image.sprite = Use[number];
    }
}
