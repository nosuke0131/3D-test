using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class breakSE : MonoBehaviour
{
    private AudioSource audioSource = null;
    public AudioClip[] SE;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void rock_attak(int damage)
    {
        if (damage < 0 || 10 > damage)
        {
            Debug.Log("ë∂ç›ÇµÇ»Ç¢ílÇ≈Ç∑");
            return;
        }
        audioSource.PlayOneShot(SE[damage]);
    }
}
