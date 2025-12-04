using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spider : MonoBehaviour
{
    public int damage;
    public int health;
    public GameObject coins;
    public GameObject spikeBlood;

    public GameObject spiderSound;
    public GameObject deathSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<Player>())
        {
            other.GetComponent<Player>().health -= damage;
            Instantiate(spiderSound, transform.position, Quaternion.identity);
        }
    }

    void Update()
    {
        if(health <= 0)
        {
            Instantiate(coins, transform.position, Quaternion.identity);
            Instantiate(spikeBlood, transform.position, Quaternion.identity);
            Instantiate(deathSound, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
