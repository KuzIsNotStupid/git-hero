using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollController : MonoBehaviour
{
    public int index;

    public GameObject panel01;
    public GameObject panel02;
    public GameObject panel03;

    public GameObject scrollSound;

    public void ArrowNext()
    {
        index++;
        Instantiate(scrollSound, transform.position, Quaternion.identity);
    }
    public void ArrowBack()
    {
        index -= 1;
        Instantiate(scrollSound, transform.position, Quaternion.identity);
    }

    void Update()
    {
        if(index == 0)
        {
            panel01.SetActive(true);
            panel02.SetActive(false);
            panel03.SetActive(false);
        }
        else if(index == 1)
        {
            panel01.SetActive(false);
            panel02.SetActive(true);
            panel03.SetActive(false);
        }
        else if(index == 2)
        {
            panel01.SetActive(false);
            panel02.SetActive(false);
            panel03.SetActive(true);
        }

        if(index < 0)
        {
            index = 2;
        }
        else if(index > 2)
        {
            index = 0;
        }
    }
}
