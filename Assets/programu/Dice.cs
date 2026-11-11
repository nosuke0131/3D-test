using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice : MonoBehaviour
{
    Vector3 diceEria;
    int shoot_onoff = 1;
    float x = 1, y = 1, z = 1;

    float nowTime = 0f;
    float totalTime = 0.3f;
    float fristTime = 0.3f;

    bool countOK = true;
    bool chargeing = false;
    bool JustReset = false;

    float maxSpeed = 70f;

    private Rigidbody _rb;

    public int s;

    GameObject cahra;
    AnimeterPloglam Chara3d;
    void Awake()
    {
        Physics.gravity = new Vector3(0, -30f, 0);

        _rb = GetComponent<Rigidbody>();

        if (_rb == null)
        {
            Debug.LogError("DiceにRigidbodyがありません！");
            return;
        }

        _rb.maxAngularVelocity = 200f;

        cahra = GameObject.Find("mainerModel");

        if (cahra != null)
        {
            Chara3d = cahra.GetComponent<AnimeterPloglam>();
        }
    }

    void FixedUpdate()
    {
        if (JustReset)
        {
            if (!Input.GetMouseButton(1))
            {
                JustReset = false;
            }
            return;
        }
        if (shoot_onoff == 1)
        {
            // 右クリックで発射
            if (Input.GetMouseButtonDown(1)|| Input.GetKeyUp(KeyCode.JoystickButton2))
            {
                if (x + y + z > 100f)
                {
                    totalTime = fristTime;
                    Chara3d.beast();
                    _rb.useGravity = true;

                    SEManeger.Instance.Shoot();

                    Vector3 force = new Vector3(
                        Random.Range(-50f, 50f),
                        Random.Range(50f, 70f),
                        Random.Range(50f, 70f));
                    _rb.AddForce(force);
                    Debug.Log($"{name}: AddForce called");

                    shoot_onoff = 0;
                }
            }
            // 左クリック中は回転加速
            else if (Input.GetMouseButton(0)|| Input.GetKey(KeyCode.JoystickButton2))
            {
                if (countOK) { StartCoroutine(CleaScalse()); }
                if (!chargeing)
                {
                    chargeing = true;
                    Chara3d.chaging();
                }
                _rb.isKinematic = false;
                // 徐々に加速（指数的）
                x = Mathf.Min(x * Random.Range(0.9f, 1.6f), 200f);
                y = Mathf.Min(y * Random.Range(0.9f, 1.6f), 200f);
                z = Mathf.Min(z * Random.Range(0.9f, 1.6f), 200f);

                Vector3 torque = new Vector3(x, y, z);

                // ①加速
                _rb.angularVelocity += torque * Time.fixedDeltaTime;
                // ②最大速度制限（必ず最後）
                if (_rb.angularVelocity.magnitude > maxSpeed)
                {
                    _rb.angularVelocity = _rb.angularVelocity.normalized * maxSpeed;
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                chargeing = false;
            }
        }

    }

    public void resetDice()
    {
        GameObject diceArea = GameObject.Find("d6dice");

        if (diceArea == null)
        {
            Debug.LogError("d6diceが見つかりません！");
            return;
        }

        diceEria = diceArea.transform.position;

        x = 1;
        y = 1;
        z = 1;

        // 動いている間に速度をリセット
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        // 位置を戻して静止させる
        _rb.useGravity = false;
        _rb.isKinematic = true;
        _rb.position = new Vector3(
            diceEria.x,
            diceEria.y + 1.0f,
            diceEria.z - 2
        );

        shoot_onoff = 1;
        JustReset = true;

        if (Chara3d != null)
        {
            Chara3d.sty();
            Chara3d.animContlorl("down");
        }

        Debug.Log(
            "RESET後 velocity = " + _rb.velocity +
            " / position = " + _rb.position
        );

       /* _rb.useGravity = false;
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        shoot_onoff = 0;*/
    }
    IEnumerator CleaScalse()//clearシーンの表示
    {
        countOK = false;
        SEManeger.Instance.cycle();
        while (nowTime < totalTime)
        {
            nowTime += Time.deltaTime;

            yield return null;
        }
        nowTime = 0f;
        totalTime /= 2;
        if (totalTime <= 0.1f) totalTime = 0.03f;
        countOK=true;
    }
}