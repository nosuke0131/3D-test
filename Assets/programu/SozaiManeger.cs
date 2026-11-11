using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class SozaiManeger : MonoBehaviour
{
    [System.Serializable]
    public class item
    {
        public int iron = 0;
        public int onyx = 0;
        public int ori = 0;

        public int sand = 0;
        public int woter = 0;
        public int magma = 0;

        public int Yellow = 0;
        public int blue = 0;
        public int rainbow = 0;
    }
    int sand = 0;
    int rock = 0;
    int magma = 0;
    public int ScoreCount = 0;
    public static int HighScore = 0;
    int S_syoriCount = 0;


    bool countOK=false;

    float  time = 2f; ////カウントアップの時間
    int start = 0;
    public item Item;
    public TMP_Text[] SozaiCount;
    public TMP_Text Score;

    private void Update()
    {
        if (countOK)
        {
            SozaiCount[0].text = "×" + Item.iron;
            SozaiCount[1].text = "×" + Item.sand;
            SozaiCount[2].text = "×" + Item.Yellow;
            SozaiCount[3].text = "×" + Item.onyx;
            SozaiCount[4].text = "×" + Item.woter;
            SozaiCount[5].text = "×" + Item.blue;
            SozaiCount[6].text = "×" + Item.ori;
            SozaiCount[7].text = "×" + Item.magma;
            SozaiCount[8].text = "×" + Item.rainbow;
            Score.text ="Score\n"+ScoreCount ;
        }
    }
    public void CreateSizai()
    {
        countOK = false;
        GameObject block = GameObject.Find("block_maneger");
        block_data breaker = block.GetComponent<block_data>();

        sand = breaker.break_count[0];
        rock = breaker.break_count[1];
        magma= breaker.break_count[2];
        breaker.break_count[0] = 0;
        breaker.break_count[1] = 0;
        breaker.break_count[2] = 0;
        do{                 //////砂ブロックの素材変換
            int number;
            number= Random.Range(0, 3);
            switch (number)
            {
                case 0:Item.iron++; ScoreCount +=100; break;
                case 1:Item.sand++; ScoreCount += 200; break;
                case 2:Item.Yellow++; ScoreCount += 300; break; 
            }
            sand--;
        } while (sand > 0);

        do
        {            //////石ブロックの素材変換
            int number;
            number = Random.Range(0, 3);
            switch (number)
            {
                case 0: Item.onyx++; ScoreCount += 400; break;
                case 1: Item.woter++; ScoreCount += 500; break; 
                case 2: Item.blue++; ScoreCount += 600; break;
            }
            rock--;
        } while (rock > 0);

        do{          /////////マグマブロックの素材変換
            int number;
            number = Random.Range(0, 3);
            switch (number)
            {
                case 0: Item.ori++; ScoreCount += 700; break;
                case 1: Item.magma++; ScoreCount += 800; break;
                case 2: Item.rainbow++; ScoreCount += 900; break; 
            }
            magma--;
        } while (magma > 0);


        Debug.Log("鉄" + Item.iron + " 砂" + Item.sand + " 黄色" + Item.Yellow + "\nオニ" + Item.onyx + " 水" + Item.woter + " 青" + Item.blue + "\nオリ" + Item.ori + " マグ" + Item.magma + " 虹" + Item.rainbow);
        Score.text = "Score\n";
        StartCoroutine(CountSozai(Item.iron, 0));
        StartCoroutine(CountSozai(Item.sand, 1));
        StartCoroutine(CountSozai(Item.Yellow, 2));

        StartCoroutine(CountSozai(Item.onyx, 3));
        StartCoroutine(CountSozai(Item.woter, 4));
        StartCoroutine(CountSozai(Item.blue, 5));

        StartCoroutine(CountSozai(Item.ori, 6)  );
        StartCoroutine(CountSozai(Item.magma, 7));
        StartCoroutine(CountSozai(Item.rainbow, 8));
    }
    void ScoreStart()
    {
        StartCoroutine(CountScore(ScoreCount));
    }

    IEnumerator CountSozai(int number,int count)
    {
        Debug.Log("COMEONOK");
        float elpsed = 0f;
        int end = number; 
        while (elpsed < time)
        {
            elpsed += Time.deltaTime;
            float t = elpsed / time;

            int value = Mathf.FloorToInt(Mathf.Lerp(start, end, t));
            SozaiCount[count].text ="×"+ value.ToString();

            yield return null;
        }
        SozaiCount[count].text ="×"+ end.ToString(); // 最後にピッタリ合わせる
        S_syoriCount++;
        if (S_syoriCount == 9)
        {
            S_syoriCount = 0;

            ScoreStart();
        }
    }
    IEnumerator CountScore(int count)
    {
        Debug.Log("COMEONOK");
        float scoreTime = 2.6f; //スコアを表示する時間
        float StartTime = 0.5f; //スコアの処理までの時間
        float MatiTime = 0f;     //スコア処理までの時間計測
        float elpsed = 0f;      //スコア表示中の時間計測
        int end = count;
        while (StartTime > MatiTime) //スコア表示までの待ち時間
        {
            MatiTime += Time.deltaTime;
            yield return null;
        }
        SEManeger.Instance.Count();
        while (elpsed < scoreTime)
        {
            elpsed += Time.deltaTime;
            float t = elpsed / scoreTime;

            int value = Mathf.FloorToInt(Mathf.Lerp(start, end, t));
            Score.text = "Score\n" + value.ToString();

            yield return null;
        }
        SEManeger.Instance.Total();
        Score.text = "Score\n" + end.ToString(); // 最後にピッタリ合わせる
        countOK = true;
    }
    public void LastScore()
    {
        GameObject block = GameObject.Find("block_maneger");
        block_data breaker = block.GetComponent<block_data>();

        sand = breaker.break_count[0];
        rock = breaker.break_count[1];
        magma = breaker.break_count[2];
        breaker.break_count[0] = 0;
        breaker.break_count[1] = 0;
        breaker.break_count[2] = 0;
        do
        {                 //////砂ブロックの素材変換
            int number;
            number = Random.Range(0, 3);
            switch (number)
            {
                case 0: Item.iron++; ScoreCount += 100; break;
                case 1: Item.sand++; ScoreCount += 200; break;
                case 2: Item.Yellow++; ScoreCount += 300; break;
            }
            sand--;
        } while (sand > 0);

        do
        {            //////石ブロックの素材変換
            int number;
            number = Random.Range(0, 3);
            switch (number)
            {
                case 0: Item.onyx++; ScoreCount += 400; break;
                case 1: Item.woter++; ScoreCount += 500; break;
                case 2: Item.blue++; ScoreCount += 600; break;
            }
            rock--;
        } while (rock > 0);

        do
        {          /////////マグマブロックの素材変換
            int number;
            number = Random.Range(0, 3);
            switch (number)
            {
                case 0: Item.ori++; ScoreCount += 700; break;
                case 1: Item.magma++; ScoreCount += 800; break;
                case 2: Item.rainbow++; ScoreCount += 900; break;
            }
            magma--;
        } while (magma > 0);
        if (HighScore < ScoreCount)
        {
            HighScore = ScoreCount;
        }
    }
}
