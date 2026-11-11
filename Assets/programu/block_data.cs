using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class block_data : MonoBehaviour
{
    int[,] block_eria = new int[10, 10];
    int[,] block_HP = new int[10, 10];
    int[,] block_pattern=new int[10, 10];

    // ★追加：ヒビの進行度
    float[,] crackValue;

    int[] HP =new int[] { 1, 3, 5 } ;
    public int[] break_count = new int[] {0,0,0};
    int randomBrock = 0;
    int BreakPattaen=999;

    public TMP_Text[] rock_have;

    public GameObject[] blockPosthub_block;

    public int MAP_HEIGHT;
    public int MAP_WIDTH;

    public int Break_posX;
    public int Break_posZ;

    public int player_posX;
    public int player_posZ;

    public int damege = 1;
    public Transform blockParent;

    GameObject[,] blocks;

    public Vector3 origin;
    public float tileSize = 1f;

    public ParticleSystem[] attack;

    GameObject play;
    character player;

    GameObject UIRock;
    UI_ROCK Rock;
    private void Start()
    {
        play = GameObject.Find("character");
        player = play.GetComponent<character>();

        UIRock = GameObject.Find("cube_Sand_UI");
        Rock = UIRock.GetComponent<UI_ROCK>();

        block_eria = new int[MAP_HEIGHT, MAP_WIDTH];
        block_HP = new int[MAP_HEIGHT, MAP_WIDTH];
        block_pattern = new int[MAP_HEIGHT, MAP_WIDTH]; 

        blocks = new GameObject[MAP_HEIGHT, MAP_WIDTH];

        // ★追加：ヒビ配列初期化
        crackValue = new float[MAP_HEIGHT, MAP_WIDTH];

        Debug.Log("処理OK");

        origin = new Vector3(-(MAP_WIDTH / 2), 0, -(MAP_HEIGHT / 2));

        for (int i = 0; i < MAP_HEIGHT; i++)
        {
            for (int r = 0; r < MAP_WIDTH; r++)
            {
                int block = 0;

                if (i >= player_posX-1 && i <= player_posX+1 && r >= player_posZ-1 && r <= player_posZ+1)
                {
                    block = 1;
                }

                if (block == 1)
                {
                    block_eria[i, r] = 0;
                    player.blok_pos[i, r] = 0;
                }
                else
                {
                    Vector3 pos = new Vector3();
                    pos.x = origin.x + i * tileSize;
                    pos.y = 1;
                    pos.z = origin.z + r * tileSize;

                    randomBrock = Random.Range(0, 3);

                    GameObject obj = Instantiate(blockPosthub_block[randomBrock], blockParent);
                    obj.transform.position = pos;

                    // ★重要：マテリアルを個別化
                    Renderer rend = obj.GetComponent<Renderer>();
                    rend.material = new Material(rend.material);

                    // ★ランダムなヒビ模様
                    rend.material.SetFloat("_CrackProgress", 0f);
                    rend.material.SetInt("_RandomSeed", Random.Range(0, 10000));

                    blocks[i, r] = obj;
                    player.blok_pos[i, r] = 1;
                    block_HP[i, r] = HP[randomBrock];
                    block_pattern[i, r] = randomBrock;
                }
            }
            damege = 1;
        }
        /////////////一時的に追加する分
       // break_count[0] = 10;
       // break_count[1] = 10;
       // break_count[2] = 10;
    }

    public void block_break()
    {
        // ★ヒビを進める

        crackValue[Break_posX, Break_posZ] += 0.25f;
        block_HP[Break_posX, Break_posZ] -= damege;
        crackValue[Break_posX, Break_posZ] = Mathf.Clamp01(crackValue[Break_posX, Break_posZ]);

        GameObject obj = blocks[Break_posX, Break_posZ];
        Vector3 pos = obj.transform.position;

        if (obj != null)
        {
            Renderer rend = obj.GetComponent<Renderer>();
            rend.material.SetFloat("_CrackProgress", crackValue[Break_posX, Break_posZ]);
        }

        Debug.Log("残りHP" + block_HP[Break_posX, Break_posZ]);

        player.moveCount--;
        attack[block_pattern[Break_posX, Break_posZ]].transform.position = new Vector3(pos.x, pos.y, pos.z);
        attack[block_pattern[Break_posX, Break_posZ]].Play();

        if (block_HP[Break_posX, Break_posZ] <= 0)
        {
            GameObject breakin = blocks[Break_posX, Break_posZ];

            if (obj != null)
            {
                BreakPattaen=block_pattern[Break_posX, Break_posZ];
                StartCoroutine(BreakAnimation(obj));
                SEManeger.Instance.Break();
            }

            blocks[Break_posX, Break_posZ] = null;
            player.blok_pos[Break_posX, Break_posZ] = 0;

            break_count[block_pattern[Break_posX,Break_posZ]]++;
            rock_have[block_pattern[Break_posX, Break_posZ]].text = "×" + break_count[block_pattern[Break_posX, Break_posZ]];
        }
        else
        {
            SEManeger.Instance.Atack();
        }
    }

    void Update()
    {
        rock_have[0].text = "x"  + break_count[0];
        rock_have[1].text = "x"  + break_count[1];
        rock_have[2].text = "x"  + break_count[2];
    }
    IEnumerator BreakAnimation(GameObject obj)
    {
        float time = 0f;

        Transform t = obj.transform;
        Vector3 startScale = t.localScale;
        Vector3 startPos = t.position;

        Renderer rend = obj.GetComponent<Renderer>();
        Color startColor = rend.material.color;

        if (BreakPattaen > 4)
        {
            Debug.Log("存在しません");
        }
        else if (BreakPattaen == 0)
        {
            Rock.PlayGetRock();
        }
        else if (BreakPattaen == 1)
        {
            Rock.PlayGetRock();
        }
        if (BreakPattaen == 2)
        {
            Rock.PlayGetRock();
        }


        // ① ため（少し縮む）
        while (time < 0.1f)
        {
            time += Time.deltaTime;
            t.localScale = Vector3.Lerp(startScale, startScale * 0.15f, time / 0.15f);
            yield return null;
        }

        time = 0f;

        // ③ フェードアウト＋上昇
        while (time < 0.4f)
        {
            time += Time.deltaTime;

            // 下に落ちる
            t.position += Vector3.up * Time.deltaTime * 10f;

            // 透明化
            Color c = rend.material.color;
            c.a = Mathf.Lerp(1f, 0f, time / 0.3f);
            rend.material.color = c;

            yield return null;
        }

        Destroy(obj);
    }
}
