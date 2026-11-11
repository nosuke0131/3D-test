using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SEManeger : MonoBehaviour
{
    public static SEManeger Instance;
    public AudioClip AtackSE;
    public AudioClip BreakSE;
    public AudioClip CountSE;
    public AudioClip TotalSE;
    public AudioClip cycleSE;
    public AudioClip ShootSE;
    public AudioClip walknSE;

    AudioSource SEAudio;
    // Start is called before the first frame update
    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
            SEAudio =GetComponent<AudioSource>();
    }

    public void Atack()
    {
        SEAudio.PlayOneShot(AtackSE);
        //åƒÇ—èoÇ∑Ç∆Ç´ÇÕSEManeger.Instance.Atack();
    }

    public void Break()
    {
        SEAudio.PlayOneShot(BreakSE);
        //åƒÇ—èoÇ∑Ç∆Ç´ÇÕSEManeger.Instance.Break();
    }
    public void Count()
    {
        SEAudio.PlayOneShot(CountSE);
        //åƒÇ—èoÇ∑Ç∆Ç´ÇÕSEManeger.Instance.Count();
    }
    public void Total()
    {
        SEAudio.PlayOneShot(TotalSE);
    }
    public void cycle()
    {
        SEAudio.PlayOneShot(cycleSE);
    }
    public void Shoot()
    {
        SEAudio.PlayOneShot(ShootSE);
    }
    public void walkn()
    {
        SEAudio.PlayOneShot(walknSE);

    }
}
