using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Createmaneger : MonoBehaviour
{
    bool iron =false;
    bool sand = false;
    bool Yellow = false;

    bool onyx = false;
    bool woter = false;

    bool magma = false;

    public Image[] itemButtonImage;
    public  TMP_Text[] itemButtonText;
    public Image[] ItemImage;
    public TMP_Text[] SozaiText;
    int[] plSozai=new int[6];
    int[] Sozaikari=new int[6];
    private SozaiManeger Sozai;

    bool[] element =new bool[6];
    private void Start()
    {
        Debug.Log("SozaiText : " + SozaiText.Length);
        Debug.Log("itemButtonText : " + itemButtonText.Length);
        Debug.Log("ItemImage : " + ItemImage.Length);
        GameObject sozai = GameObject.Find("Sozaimaneger");
        Sozai = sozai.GetComponent<SozaiManeger>();

        for (int i = 0; i < 6; i++)
        {
            plSozai[i] = 3;
            element[i] = false;
        }
    }
    public void OnButtonClicked(string buttonId)
    {
        Debug.Log("押されたボタン" + buttonId);
        switch (buttonId)
        {
            case "1-1":
                if (iron == false) {ironCreate();}
                break;

            case "1-2":
                if (sand == false) { sandCreate(); }
                break;

            case "1-3":
                if (Yellow == false) { YellowCreate(); }
                break;

            case "2-1":
                if (onyx == false) { onyxCreate(); }
                break;

            case "2-2":
                if (woter == false) { woterCreate(); }
                break;

            case "3-1":
                if (magma == false) { magmaCreate(); }
                break;
            default:
                Debug.LogWarning("不明なボタンID: " + buttonId);
                break;
        }
        sozaiHavetext();
    }
    void ironCreate()
    {
        if (!iron)
        {
            GameObject sozai = GameObject.Find("Sozaimaneger");
            Sozai = sozai.GetComponent<SozaiManeger>();

            if (Sozai.Item.iron >= 3)
            {
                GameObject block = GameObject.Find("block_maneger");
                block_data breaker = block.GetComponent<block_data>();

                breaker.damege++;

                Sozai.Item.iron = Sozai.Item.iron - 3;
                Sozai.ScoreCount -= 3 * 100;
                iron = true;
                itemButtonText[0].text = "GET!!";
                element[0] = true;

                ItemImage[0].color = Color.white;
            }
        }
    }
    void sandCreate()
    {
        if (!sand)
        {
            GameObject sozai = GameObject.Find("Sozaimaneger");
            Sozai = sozai.GetComponent<SozaiManeger>();

            if (Sozai.Item.sand >= 3)
            {
                GameObject DiceCount = GameObject.Find("CountManeger");
                CountManeger Dice = DiceCount.GetComponent<CountManeger>();

                GameObject play = GameObject.Find("character");
                character player = play.GetComponent<character>();

                Sozai.Item.sand = Sozai.Item.sand - 3;
                Sozai.ScoreCount -= 3 * 200;
                sand = true;
                element[1] = true;

                itemButtonText[1].text = "GET!!";
                ItemImage[1].color = Color.white;

                Dice.SandON = true;
                player.sand = true;
                //ダイスの追加

            }
        }
    }
    void YellowCreate()
    {
        if (!Yellow)
        {
            GameObject sozai = GameObject.Find("Sozaimaneger");
            Sozai = sozai.GetComponent<SozaiManeger>();

            if (Sozai.Item.Yellow >= 3)
            {
                GameObject play = GameObject.Find("character");
                character player = play.GetComponent<character>();

                Sozai.Item.Yellow = Sozai.Item.Yellow - 3;
                Sozai.ScoreCount -= 3 * 300;
                Yellow = true;
                element[2] = true;

                itemButtonText[2].text = "GET!!";
                ItemImage[2].color = Color.white;

                player.Sandboots = true;

                //水上歩行

            }
        }
    }
    void onyxCreate()
    {
        if (!onyx)
        {
            GameObject sozai = GameObject.Find("Sozaimaneger");
            Sozai = sozai.GetComponent<SozaiManeger>();

            if (Sozai.Item.onyx >= 3)
            {
                GameObject block = GameObject.Find("block_maneger");
                block_data breaker = block.GetComponent<block_data>();

                breaker.damege++;

                Sozai.Item.onyx = Sozai.Item.onyx - 3;
                Sozai.ScoreCount -= 3 * 400;
                onyx = true;
                element[3] = true;

                itemButtonText[3].text = "GET!!";
                ItemImage[3].color = Color.white;

            }
        }
    }
    void woterCreate()
    {
        if (!woter)
        {
            GameObject sozai = GameObject.Find("Sozaimaneger");
            Sozai = sozai.GetComponent<SozaiManeger>();

            if (Sozai.Item.woter >= 3)
            {
                GameObject block = GameObject.Find("block_maneger");
                block_data breaker = block.GetComponent<block_data>();

                Sozai.Item.woter = Sozai.Item.woter - 3;
                Sozai.ScoreCount -= 3 * 500;
                woter = true;
                itemButtonText[4].text = "GET!!";
                ItemImage[4].color = Color.white;

                element[4] = true;

                GameObject DiceCount = GameObject.Find("CountManeger");
                CountManeger Dice = DiceCount.GetComponent<CountManeger>();

                GameObject play = GameObject.Find("character");
                character player = play.GetComponent<character>();

                Dice.WoterON = true;
                player.Woter = true;

            }
        }
    }
    void magmaCreate()
    {
        if (!magma)
        {
            GameObject sozai = GameObject.Find("Sozaimaneger");
            Sozai = sozai.GetComponent<SozaiManeger>();

            if (Sozai.Item.magma >= 3)
            {
                GameObject play = GameObject.Find("character");
                character player = play.GetComponent<character>();

                Sozai.Item.magma = Sozai.Item.magma - 3;
                Sozai.ScoreCount -= 3 * 800;
                magma = true;
                element[5] = true;

                itemButtonText[5].text = "GET!!";
                ItemImage[5].color = Color.white;

                player.MagmaBoots = true;

                //溶岩歩行

            }
        }
    }

    public void sozaiHavetext()
    {

        Sozaikari[0] = Sozai.Item.iron;
        Sozaikari[1] = Sozai.Item.sand;
        Sozaikari[2] = Sozai.Item.Yellow;
        Sozaikari[3] = Sozai.Item.onyx;
        Sozaikari[4]= Sozai.Item.woter;
        Sozaikari[5]= Sozai.Item.magma;
        for (int i = 0; i < 6; i++)
        {
            SozaiText[i].text = Sozaikari[i] + " / " + plSozai[i];

            if (element[i])
            {
                itemButtonText[i].text = "GET！";
                itemButtonText[i].color = new Color32(255, 250, 82, 255);
                itemButtonImage[i].color = new Color32(152, 251, 152, 255);
            }
            else
            {
                if (Sozaikari[i] >= plSozai[i])
                {
                    itemButtonText[i].text = "制作可能！";
                    itemButtonText[i].color = new Color32(255, 250, 82, 255);
                    itemButtonImage[i].color = new Color32(152, 251, 152, 255);
                }
                else
                {
                    itemButtonText[i].text = "制作不可...";
                    itemButtonText[i].color = new Color32(255, 82, 102, 255);
                    itemButtonImage[i].color = new Color32(74, 74, 74, 255);
                }
            }
        }
    }
}
