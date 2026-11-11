using System.Collections;
using TMPro;
using UnityEngine;

public class character : MonoBehaviour
{
    [SerializeField] private GameObject diceObject;
    [SerializeField] public GameObject SandObject;
    [SerializeField] public GameObject WoterObject;
    [SerializeField] public GameObject MainCamera;

    public GameObject clickText;
    public GameObject dicePanel;

    GameObject cahra;
    AnimeterPloglam Chara3d;
    Vector3 CameraPos=Vector3.zero;

    public bool sand = false;
    bool sandFirst=false;

    public bool Woter = false;
    public bool Sandboots=false;
    public bool MagmaBoots=false;
    public bool CameraOK = false;
    bool WoterFirst = false;
    bool moveonoff = false;

    public float tileSize = 1.0f;
    public Vector3 origin = Vector3.zero;

    int timeCount = 0;
    int turnCount = 1;    //一日のうち動いたターン数の値
    int dayCount = 1;     //何日立ったかの値
    int CleearCount = 5;  //クリアまでの基準値
    int[,] player_pos = new int[10, 10];
    public int[,] blok_pos = new int[10, 10];
    public int[,] player_point = new int[11, 11];//プレイヤーのいる地面のデータ。1＝土、2＝池、3＝マグマ（未実装）

    public int play_x, play_y;

    public int eriaPos_x = 10;
    public int eriaPos_z = 10;

    public int moveCount=0; 

    public TMP_Text dice_have;
    public TMP_Text Turn;
    public TMP_Text Day;
    public TMP_Text ClearScore;

    public GameObject SozaiBase;
    public GameObject SozaiGet;
    public GameObject SozaiCreat;
    public GameObject elementUI;
    public GameObject sozaieface;
    public GameObject ClearScine;
    public GameObject controller;

    public Transform target;
    public Transform clearMenu;

    GameObject Camera;
    CameraManeger cameraobj;

    GameObject saikoro;
    Dice dice;

    GameObject Count;
    dice_count count;

    GameObject suna;
    Dice2 sanddice;

    GameObject woter;
    Dice3 Woterdice;

    GameObject Sozai;
    SozaiManeger sozai;

    GameObject block;
    block_data breaker;
    void Start()
    {
        Camera = GameObject.Find("CametaManeger");
        cameraobj = Camera.GetComponent<CameraManeger>();

        diceObject.SetActive(true);
        saikoro = GameObject.Find("Dice_d6");
        dice = saikoro.GetComponent<Dice>();
        diceObject.SetActive(false);

        cahra = GameObject.Find("mainerModel");
        Chara3d = cahra.GetComponent<AnimeterPloglam>();

        Sozai = GameObject.Find("Sozaimaneger");
        sozai = Sozai.GetComponent<SozaiManeger>();

        block = GameObject.Find("block_maneger");
        breaker = block.GetComponent<block_data>();

        SozaiGet.SetActive(false);
        SozaiBase.SetActive(false);
        controller.SetActive(false);
        Debug.Log("展" + play_x + " " + play_y);
        player_pos = new int[eriaPos_x, eriaPos_z];
        blok_pos = new int[eriaPos_x, eriaPos_z];
        moveCount = 0;
        player_pos[play_x, play_y] = 1;
        origin = new Vector3(-(eriaPos_x / 2), 0, -(eriaPos_z / 2));

        Sandboots = false;
        MagmaBoots = false;
        CameraOK= false;

        Day.text = dayCount + "DAY";
        Turn.text = turnCount + "turn";

        UpdatePosition();
        cameraobj.CameraRotsion();

        Debug.Log("初期位置: " + play_x + "," + play_y);
        Debug.Log("地面: " + player_point[play_x, play_y]);
        Debug.Log("ブロック: " + blok_pos[play_x, play_y]);

        // 範囲チェック付きログ
        if (IsInside(play_x, play_y + 1))
            Debug.Log("上: " + player_point[play_x, play_y + 1]);
        if (IsInside(play_x, play_y - 1))
            Debug.Log("下: " + player_point[play_x, play_y - 1]);
        if (IsInside(play_x + 1, play_y))
            Debug.Log("右: " + player_point[play_x + 1, play_y]);

        diceTrue();
    }

    void UpdatePosition()
    {
        Vector3 pos = new Vector3();
        pos.x = origin.x + play_x * tileSize;
        pos.y = 0.5f;
        pos.z = origin.z + play_y * tileSize;

        transform.position = pos;

        CameraPos = pos;
        CameraPos.y = CameraPos.y + 4.0f;
        CameraPos.z = CameraPos.z - 2.5f;
        MainCamera.transform.position = CameraPos;

    }

    void Update()
    {
        float Croosx = Input.GetAxis("crosskeyX");
        float Croosy = Input.GetAxis("crosskeyY");

        Debug.Log(Croosx + " " + Croosy);

        dice_have.text = "" + moveCount;
        if (moveCount > 0)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow) || Croosy == 1) { moveing(1); }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Croosy == -1) { moveing(2); }
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Croosx == -1) { moveing(3); }
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Croosx == 1) { moveing(4); }
            else moveonoff = false;
        }
    }

    public void moveing(int keypos)
    {
        if (!moveonoff)
            moveonoff = true;
        else
            return;
        // 上
        if (keypos == 1)
            {
                Chara3d.animContlorl("up");

                int nx = play_x;
                int ny = play_y + 1;

            if (IsInside(nx, ny))
                {
                    if ((player_point[nx, ny] == 1||
                    (player_point[nx, ny] == 2 && Sandboots)||
                    (player_point[nx, ny] == 3 && MagmaBoots))
                    && blok_pos[nx, ny] == 0)
                    {
                        play_y++;
                        SEManeger.Instance.walkn();
                    }

                    else if (blok_pos[nx, ny] == 1)
                    {
                        break_shoot(nx, ny);
                    }
                }
            }

            // 下
            else if (keypos == 2)
            {
                Chara3d.animContlorl("down");
                int nx = play_x;
                int ny = play_y - 1;
            if (IsInside(nx, ny))
                    {
                    if ((player_point[nx, ny] == 1 ||
                    (player_point[nx, ny] == 2 && Sandboots) ||
                    (player_point[nx, ny] == 3 && MagmaBoots))
                    && blok_pos[nx, ny] == 0)
                    {
                        play_y--;
                    SEManeger.Instance.walkn();
                }
                    else if (blok_pos[nx, ny] == 1)
                    {
                        break_shoot(nx, ny);
                    }
                }
            }

            // 左
            else if (keypos == 3)
            {
                Chara3d.animContlorl("left");
                int nx = play_x - 1;
                int ny = play_y;
            if (IsInside(nx, ny))
                {
                    if ((player_point[nx, ny] == 1 ||
                    (player_point[nx, ny] == 2 && Sandboots) ||
                    (player_point[nx, ny] == 3 && MagmaBoots))
                    && blok_pos[nx, ny] == 0)
                    {
                        play_x--;

                    SEManeger.Instance.walkn();
                    }
                    else if (blok_pos[nx, ny] == 1)
                    {
                        break_shoot(nx, ny);
                    }
                }
            }

            // 右
            else if (keypos == 4)
            {
                Chara3d.animContlorl("right");
                int nx = play_x + 1;
                int ny = play_y;
            if (IsInside(nx, ny))
                {
                    if ((player_point[nx, ny] == 1 ||
                    (player_point[nx, ny] == 2 && Sandboots) ||
                    (player_point[nx, ny] == 3 && MagmaBoots))
                    && blok_pos[nx, ny] == 0)
                    {
                     play_x++;
                    SEManeger.Instance.walkn();
                    }   
                    else if (blok_pos[nx, ny] == 1)
                    {
                        break_shoot(nx, ny);
                    }
                }
            }

            UpdatePosition();
            keypos = 0;

            Debug.Log(play_x + " " + play_y);
    }

    // ★範囲チェック関数（超重要）
    bool IsInside(int x, int y)
    {
        return x >= 0 && x < eriaPos_x && y >= 0 && y < eriaPos_z;
    }

    void break_shoot(int x, int y)
    {

        breaker.Break_posX = x;
        breaker.Break_posZ = y;
        breaker.block_break();

        Chara3d.mining();
        if (moveCount == 0)
        { //diceの出現
            timeCount++;
            controller.SetActive(false);
            if (timeCount >= 3)
            {
                if (dayCount >= CleearCount)//dayCountが基準値に達していれば
                {
                    sozai.LastScore();
                    StartCoroutine(CleaScalse());//ゲームクリア画面の表示
                }
                else
                {
                    SozaiBase.gameObject.SetActive(true);
                    SozaiGet.gameObject.SetActive(true);
                    elementUI.gameObject.SetActive(false);
                    SozaiCreat.gameObject.SetActive(false);

                    StartCoroutine(ScaleRoutine());
                    timeCount = 0;
                }
            }
            else
            {
                CameraOK=false;
                diceTrue();//ダイスの表示
            }
        }
    }
    IEnumerator ScaleRoutine()//だんだん大きく（表示）
    {
        float nowTime = 0f;
        float totalTime = 0.3f;
        target.localScale = Vector3.zero;
        Vector3 start = Vector3.zero;
        Vector3 end = new Vector3(0.9f,0.9f,0.9f);

        SozaiCreat.SetActive(false);
        sozaieface.SetActive(true);

        GameObject Change = GameObject.Find("BaseChanger");
        ChangeBUtton change = Change.GetComponent<ChangeBUtton>();
        change.now = 0;
        while (nowTime < totalTime)
        {
            nowTime += Time.deltaTime;
            float t = nowTime / totalTime;

            target.localScale = Vector3.Lerp(start, end, t);
            yield return null;
        }
        target.localScale = end;
        sozai.CreateSizai();
    }
    IEnumerator ScaleEnd()//アイテム画面を閉じる
    {
        float nowTime = 0f;
        float totalTime = 0.3f;

        Vector3 start = Vector3.one;
        Vector3 end = Vector3.zero;
        while (nowTime < totalTime)
        {
            nowTime += Time.deltaTime;
            float t = nowTime / totalTime;

            target.localScale = Vector3.Lerp(start, end, t);
            yield return null;
        }
        target.localScale = end;

        SozaiGet.gameObject.SetActive(false);
        SozaiBase.gameObject.SetActive(false);
        elementUI.gameObject.SetActive(true);

    }
    public void menuClose()
    {
        turnCount = 0;
        dayCount++;
        Day.text = dayCount + "DAY";
        StartCoroutine(ScaleEnd());
        diceTrue();
    }

    void diceTrue()//サイコロの表示
    {
        diceObject.SetActive(true);
        cameraobj.CameraRotsion();

        clickText.SetActive(true);

        Count = GameObject.Find("dicedememanager");
        count = Count.GetComponent<dice_count>();

        if (sand) {//砂のダイスを取得しているときのみに限る
            if (sandFirst == false)
            {
                SandObject.SetActive(true);
                sandFirst = true; dice_count.SandON = true;

                suna = GameObject.Find("SandDice");
                sanddice = suna.GetComponent<Dice2>();
            }//始めて獲得したときのみの処理


            count.onoff2 = false;
            sanddice.resetDice();
         }
        if (Woter)
        {
            if (!WoterFirst)
            {
                WoterObject.SetActive(true);
                WoterFirst = true;dice_count.WoterON = true;

                woter = GameObject.Find("DiceWoter");
                Woterdice = woter.GetComponent<Dice3>();
            }

            count.onoff3 = false;
            Woterdice.resetDice();
        }

        dicePanel.transform.position= new Vector3
        (
            this.transform.position.x,
            2,
            this.transform.position.z+3.2f
        );
        //yは２、ｚは-６．８
        //x=0,z=-10
        turnCount++;
        Turn.text = turnCount + "turn";

        dice.resetDice();
    }

    IEnumerator CleaScalse()//clearシーンの表示
    {
        float nowTime = 0f;
        float totalTime = 0.3f;
        clearMenu.localScale = Vector3.zero;
        Vector3 start = Vector3.zero;
        Vector3 end = Vector3.one;

        ClearScine.gameObject.SetActive(true);

        while (nowTime < totalTime)
        {
            nowTime += Time.deltaTime;
            float t = nowTime / totalTime;

            clearMenu.localScale = Vector3.Lerp(start, end, t);
            yield return null;
        }
        clearMenu.localScale = end;

        StartCoroutine(ClearSocre());
    }
    IEnumerator ClearSocre()
    {
        float scoreTime = 3.0f; //スコアを表示する時間
        float StartTime = 0.5f; //スコアの処理までの時間
        float MatiTime = 0f;     //スコア処理までの時間計測
        float elpsed = 0f;      //スコア表示中の時間計測
        int end = sozai.ScoreCount;
        int start = 0;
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
            ClearScore.text = "Total Score\n" + value.ToString();

            yield return null;
        }
        SEManeger.Instance.Total();
        ClearScore.text = "Total Score\n" + end.ToString(); // 最後にピッタリ合わせる

    }

    public void contloorer_ON()
    {
        controller.SetActive(true);
    }
}