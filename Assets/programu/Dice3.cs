using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice3 : MonoBehaviour
{
    Vector3 diceEria;
    int shoot_onoff = 1;
    float x = 1, y = 1, z = 1;

    float maxSpeed = 70f;

    private Rigidbody _rb;

    public int s;
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.maxAngularVelocity = 200f;   // 上限は広めに（内部制限)
        resetDice();
    }

    void FixedUpdate()
    {
        Debug.Log("S=" + s);
        if (shoot_onoff == 1)
        {
            // 右クリックで発射
            if (Input.GetMouseButtonDown(1)||Input.GetKeyUp(KeyCode.JoystickButton2))
            {
                if (x + y + z > 100f)
                {
                    _rb.useGravity = true;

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
            else if (Input.GetMouseButton(0)||Input.GetKey(KeyCode.JoystickButton2))
            {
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
        }
    }

    public void resetDice()
    {
        diceEria = GameObject.Find("d6dice").transform.position;
        x = 1; y = 1; z = 1;
        Debug.Log("DiceOK");
        _rb.angularVelocity = Vector3.zero;
        _rb.velocity = Vector3.zero;
        _rb.useGravity = false;
        Vector3 torq = new Vector3(
        Random.Range(0, 10),
        Random.Range(0, 10),
        0
        );
        _rb.AddTorque(torq);
        shoot_onoff = 1;
        transform.position = new Vector3(diceEria.x - 2.0f, diceEria.y + 1.0f, diceEria.z - 2);
    }
}
