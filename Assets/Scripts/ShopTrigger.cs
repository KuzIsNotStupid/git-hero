using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopTrigger : MonoBehaviour
{
    public GameObject shopButton;
    public GameObject shopPanel;
    public GameObject clickSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<Player>())
        {
            shopButton.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Player>())
        {
            shopButton.SetActive(false);
            shopPanel.SetActive(false);
        }
    }

    public void ShopOpen()
    {
        Instantiate(clickSound, transform.position, Quaternion.identity);
        shopPanel.SetActive(true);
    }

    public void ShopClose()
    {
        Instantiate(clickSound, transform.position, Quaternion.identity);
        shopPanel.SetActive(false);
    }
}
