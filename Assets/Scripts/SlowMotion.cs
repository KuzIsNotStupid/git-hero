using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowMotion : MonoBehaviour
{
    public void SlowEffect()
    {
        StartCoroutine(slowMotion());
    }

    IEnumerator slowMotion()
    {
        Time.timeScale = 0.5f;
        yield return new WaitForSeconds(0.4f);
        Time.timeScale = 1.25f;
    }
}
