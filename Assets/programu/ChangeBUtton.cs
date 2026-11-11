using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChangeBUtton : MonoBehaviour
{
    public GameObject CreateBase;
    public GameObject SozaiBase;

    public TMP_Text button;
    public int now=0;
    public void pushButton()
    {
        if (now == 0)
        {
            SozaiBase.SetActive(false);
            CreateBase.SetActive(true);
            now++;
            button.text = "ITEM";

            GameObject create = GameObject.Find("CreateManeger");
            Createmaneger Create = create.GetComponent<Createmaneger>();
            Create.sozaiHavetext();

        }
        else if (now == 1)
        {
            CreateBase.SetActive(false);
            SozaiBase.SetActive(true);
            now = 0;
            button.text = "CREATE";
        }
    }
}
