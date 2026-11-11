using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CountManeger : MonoBehaviour
{
    [SerializeField] private GameObject diceObject;
    [SerializeField] private GameObject SandObject;
    [SerializeField] private GameObject WoterObject;

    public TMP_Text dice_have;
    public TMP_Text Sand_have;
    public GameObject clickText;
    int TotalCount = 0;

    public bool onoff = false;
    public bool SandON = false;
    public bool WoterON = false;
    public bool onoff1 = false, onoff2 = true, onoff3 = true;

    public bool DiceSand = false;
    public bool DiceWoter = false;

    public void count_text(int deme1 ,int deme2, int deme3)
    {
        GameObject play = GameObject.Find("character");
        character player = play.GetComponent<character>();

        TotalCount = deme1 + deme2 + deme3;
        dice_have.text = "" + TotalCount;
        player.moveCount = TotalCount;
        player.contloorer_ON();

        clickText.SetActive(false);
        diceObject.SetActive(false);
        if (DiceSand) { SandObject.SetActive(false); }
        if (DiceWoter) { WoterObject.SetActive(false); }

        //deme‚Ìreset
        deme1 = 0;
        deme2 = 0;
        deme3 = 0;

        onoff = false;
    }
}
