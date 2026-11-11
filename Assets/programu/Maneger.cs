using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Maneger : MonoBehaviour
{
    int[,] eria = new int[10, 10];

    public Transform blockParent;
    public GameObject blockPrehub_earth;
    public GameObject blockPosthub_Water;
    public GameObject blockPosthub_Magma;

    public const int MAP_WIDTH = 20;   // 全体の横幅の広さ
    public const int MAP_HEIGHT = 20;  // 全体の縦縦の広さ
    private const int GENRETE_RATIO_ERATH = 80; //土が置かれる確率

    int centerx;
    int centerz;
    // ★ 追加：基準座標
    private Vector3 origin;
    private float tileSize = 1f;

    void Awake()
    {
        eria=new int [MAP_WIDTH, MAP_HEIGHT];
        // ===== character取得 =====
        GameObject play = GameObject.Find("character");
        character player = play.GetComponent<character>();

        GameObject block = GameObject.Find("block_maneger");
        block_data breaker = block.GetComponent<block_data>();

        player.eriaPos_x = MAP_HEIGHT;
        player.eriaPos_z = MAP_WIDTH;

        breaker.MAP_HEIGHT = MAP_HEIGHT;
        breaker.MAP_WIDTH = MAP_WIDTH;
        

        // ===== 座標の基準を統一 =====
        origin = new Vector3(
            -(MAP_WIDTH / 2f),
            0f,
            -(MAP_HEIGHT / 2f)
        );

        // ===== プレイヤー初期位置（配列の中央） =====
        centerx = MAP_WIDTH / 2;
       // centerz = MAP_HEIGHT / 2;
        centerz = 0;

        Debug.Log("マップ初期値" + centerx + " " + centerz);
        player.play_x = centerx;
        player.play_y = centerz;

        breaker.player_posX = centerx;
        breaker .player_posZ = centerz;

        // ===== マップ生成 =====
        for (int i = 0; i < MAP_WIDTH; i++)
        {
            for (int j = 0; j < MAP_HEIGHT; j++)
            {
                Vector3 pos = new Vector3(
                    origin.x + i * tileSize,
                    0f,
                    origin.z + j * tileSize
                );

                // ===== 地形決定 =====

                int rand = Random.Range(0, 100);
                bool isGrass = rand < GENRETE_RATIO_ERATH;

                if (Mathf.Abs(i - centerx) <= 2 && Mathf.Abs(j - centerz) <= 2)
                {
                    isGrass = true;
                }
                GameObject obj;

                if (isGrass)
                {
                    obj = Instantiate(blockPrehub_earth, blockParent);//土の設置
                    eria[i, j] = 1;
                }
                else
                {
                    int x = Random.Range(0, 2);
                    if (x == 1)
                    {
                        obj = Instantiate(blockPosthub_Water, blockParent);//池の設置
                        eria[i, j] = 2;
                    }
                    else
                    {
                        obj = Instantiate(blockPosthub_Magma, blockParent);//池の設置
                        eria[i, j] = 3;
                    }
                }

                // ★ 位置適用
                obj.transform.position = pos;
            }
        }

        // ★ 最後に一度だけ代入（毎回やる必要なし）
        player.player_point = eria;
    }

    void Update()
    {

    }
}