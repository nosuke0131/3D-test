using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_ROCK : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0, 90, 0);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    public void PlayGetRock()
    {
        transform.localScale = new Vector3(100,100,100);
        StartCoroutine(get_rock());
    }

    IEnumerator get_rock()
    {
        Debug.Log("ˆ—OK");
        float duration = 0.1f;
        float time = 0f;

        Vector3 originalScale = transform.localScale;
        Vector3 bigScale = originalScale * 1.5f; // Šg‘å”{—¦

        // ˆêu‘å‚«‚­‚·‚é
        transform.localScale = bigScale;

        // Œ³‚É–ß‚·ƒAƒjƒ[ƒVƒ‡ƒ“
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            transform.localScale = Vector3.Lerp(bigScale, originalScale, t);

            yield return null;
        }

        // ”O‚Ì‚½‚ßŒ³‚É–ß‚·
        transform.localScale = originalScale;
    }
}