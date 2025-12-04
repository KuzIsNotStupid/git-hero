using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cash : MonoBehaviour
{
    public bool spawnOfCars = false;
    public GameObject cashSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<Player>())
        {
            spawnOfCars = true;
            other.GetComponent<Player>().cash++;
            Instantiate(cashSound, transform.position, Quaternion.identity);
            this.gameObject.SetActive(false);
        }
    }
}
