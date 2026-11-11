using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class dice_count : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb1;
    [SerializeField] private Rigidbody _rb2;
    [SerializeField] private Rigidbody _rb3;

    int count_deme=0;
    int count_deme2=0;
    int count_deme3=0;

    public static bool SandON = false;
    public static bool WoterON = false;
    public bool onoff1 = false,onoff2=true,onoff3=true;

    public bool DiceSand = false;
    public bool DiceWoter = false;

    GameObject Camera;
    CameraManeger maincamera; 

    GameObject Count;
    CountManeger countdice;

    private void Awake()
    {
        onoff1= false;
        onoff2 = true;
        onoff3 = true;

        SandON = false;
        WoterON = false;
        DiceSand = false;
        DiceWoter = false;

        Camera = GameObject.Find("CametaManeger");
        maincamera = Camera.GetComponent<CameraManeger>();

        Count = GameObject.Find("CountManeger");
        countdice = Count.GetComponent<CountManeger>();
    }
    private void OnTriggerStay(Collider col)
    {
        if (_rb1.IsSleeping()&& col.CompareTag("DiceBase")) { DiceCount_no(col); }
        if (_rb2.IsSleeping()&& col.CompareTag("DiceSand")&&SandON) { DiceCount_sa(col); }
        if (_rb3.IsSleeping()&& col.CompareTag("DiceWoter") && WoterON) { DiceCount_wo(col); }
    }

    void DiceCount_no(Collider col)//通常ダイスが振った時の出目
    {
        switch (col.gameObject.name)
        {
            case "1":
                Debug.Log("BaseDice6");
                count_deme = 6;
                break;
            case "2":
                Debug.Log("BaseDice5");
                count_deme = 5;
                break;
            case "3":
                Debug.Log("BaseDice4");
                count_deme = 4;
                break;
            case "4":
                Debug.Log("BaseDice3");
                count_deme = 3;
                break;
            case "5":
                Debug.Log("BaseDice2");
                count_deme = 2;
                break;
            case "6":
                Debug.Log("BaseDice1");
                count_deme = 1;
                break;
            default:
                throw new System.Exception("不明な数字 ベースサイコロ");
        }
        onoff1 = true;
        count();
    }

    void DiceCount_sa(Collider col)
    {
        Debug.Log("sandpam");
        switch (col.gameObject.name)
        {
            case "1a":
                Debug.Log("SandDice1");
                count_deme2 = 1;
                break;
            case "2a":
                Debug.Log("SandDice2");
                count_deme2 = 2;
                break;
            case "3a":
                Debug.Log("SandDice3");
                count_deme2 = 3;
                break;
            default:
                throw new System.Exception("不明な数字　砂ダイス"
            );
        }
        onoff2 = true;
        count();
    }

    void DiceCount_wo(Collider col)
    {
        Debug.Log("WoterDice");
        switch (col.gameObject.name)
        {
            case "1b":
                Debug.Log("SandDice1");
                count_deme3 = 4;
                break;
            case "2b":
                Debug.Log("SandDice2");
                count_deme3 = 5;
                break;
            case "3b":
                Debug.Log("SandDice3");
                count_deme3 = 6;
                break;
            case "4b":
                Debug.Log("SandDice1");
                count_deme3 = 1;
                break;
            case "5b":
                Debug.Log("SandDice2");
                count_deme3 = 2;
                break;
            case "6b":
                Debug.Log("SandDice3");
                count_deme3 = 3;
                break;
            default:
                throw new System.Exception("不明な数字　砂ダイス"
            );
        }
        onoff3 = true;
        count();
    }

    void count()
    {
        if (onoff1 && onoff2 && onoff3)
        {
            Debug.Log("Base= " + count_deme + onoff1 +
                      "Sand= " + count_deme2 + onoff2 +
                      "wotwer= " + count_deme3 + onoff3
                      );
            onoff1 = false;
            if (SandON) { onoff2 = false; }
            if (WoterON){ onoff3 = false; }

            maincamera.kyaraAction();

            countdice.count_text(count_deme,count_deme2,count_deme3);

            count_deme = 0;
            count_deme2 = 0;
            count_deme3 = 0;

        }
    }
}