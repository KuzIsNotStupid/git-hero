using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Car : MonoBehaviour
{
    public float speed;
    public int health;
    Player player;
    public GameObject bullet;
    public GameObject exploreEffect;

    public float startTimeBtwShoot;
    private float timeBtwShoot;
    public Transform firePos;

    SlowMotion slowMotion;
    public GameObject boomSound;

    void Start()
    {
        player = FindObjectOfType<Player>();
        slowMotion = FindObjectOfType<SlowMotion>();
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);

        if(health <= 0)
        {
            Instantiate(exploreEffect, transform.position, Quaternion.identity);
            Instantiate(boomSound, transform.position, Quaternion.identity);
            slowMotion.SlowEffect();
            Destroy(gameObject);
        }

        if(timeBtwShoot <= 0)
        {
            Instantiate(bullet, firePos.position, firePos.rotation);
            timeBtwShoot = startTimeBtwShoot;
        }
        else
        {
            timeBtwShoot -= Time.deltaTime;
        }

        if(player.transform.position.x < transform.position.x)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
    }

    public void DamageCar(int damage)
    {
        health -= damage;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<Zombie>() || collision.gameObject.GetComponent<PigEnemy>() || collision.gameObject.GetComponent<Car>())
        {
            health = 0;
        }
    }
}
