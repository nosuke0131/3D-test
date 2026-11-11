using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimeterPloglam : MonoBehaviour
{
    Animator  cahra;
    Vector3 rota = new Vector3(0, 180, 0);
    // Start is called before the first frame update
    void Start()
    {
        cahra = GetComponent<Animator>();
        cahra.Play("Idle01");
    }
    public void animContlorl(string houkou)
    {
        rota= Vector3.zero;
        switch (houkou)
        {
            case "up":
                rota.y = 180;
                break;
            case "right":
                rota.y = 270;
                break;
            case "left":
                rota.y = 90;
                break;
            case "down":
                rota.y = 0;
                break;
            default:
                Debug.Log("ïsñæÇ»êîílÇ≈Ç∑");
            break;
        }
        this.transform.rotation = Quaternion.Euler(rota);
        cahra.Play("Walk01");
    }
    public void mining()
    {
        cahra.Play("Mining");
    }

    public void chaging()
    {
        cahra.Play("ChageStartAnimetion");
    }

    public void beast()
    {
        cahra.Play("ChagBerstAnimetion");
    }

    public void sty()
    {
        cahra.Play("Afk01");
    }
}
