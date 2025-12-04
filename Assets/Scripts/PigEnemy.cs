using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PigEnemy : MonoBehaviour
{
    public float speed;
    bool moving = false;
    Player player;
    Animator animator;

    public int health;
    public int damage;

    public LayerMask playerMask;
    public Transform movePos;
    public float moveRange;

    public Transform shotPos;
    public GameObject bullet;

    private float timeBtwShoot;
    public float startTimeBtwShoot;

    public enum TypeEnemies { PigEnemy, Man}
    public TypeEnemies typeEnemies;

    SlowMotion slowMotion;

    public GameObject bloodPigEnemy;
    public GameObject bloodDamage;
    public GameObject attackSound;
    public GameObject deathSound;

    void Start()
    {
        animator = GetComponent<Animator>();
        player = FindObjectOfType<Player>();
        slowMotion = FindObjectOfType<SlowMotion>();
    }

    void Update()
    {
        if(moving)
        {
            if(typeEnemies == TypeEnemies.PigEnemy)
            {
                animator.SetBool("isRunning", true);
                transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
            }
            else if(typeEnemies == TypeEnemies.Man)
            {
                animator.SetTrigger("runTrigger");
                transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
                if (timeBtwShoot <= 0)
                {
                    Instantiate(bullet, shotPos.position, shotPos.rotation);
                    timeBtwShoot = startTimeBtwShoot;
                }
                else
                {
                    timeBtwShoot -= Time.deltaTime;
                }
            }
        }

        Collider2D[] playerObject = Physics2D.OverlapCircleAll(movePos.position, moveRange, playerMask);
        for (int i = 0; i < playerObject.Length; i++)
        {
            moving = true;
        }

        if(transform.position.x < player.transform.position.x)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }

        if(health <= 0)
        {
            Instantiate(bloodPigEnemy, transform.position, Quaternion.identity);
            if(typeEnemies == TypeEnemies.PigEnemy)
            {
                Instantiate(deathSound, transform.position, Quaternion.identity);
            }
            slowMotion.SlowEffect();
            Destroy(gameObject);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.GetComponent<Player>())
        {
            if(typeEnemies == TypeEnemies.PigEnemy)
            {
                animator.SetTrigger("attack");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(movePos.position, moveRange);
    }

    public void EnemyAttack()
    {
        player.health -= damage;
        Instantiate(bloodDamage, player.transform.position, Quaternion.identity);
        Instantiate(attackSound, player.transform.position, Quaternion.identity);
    }

    public void DamageZombie(int damage)
    {
        health -= damage;
        Instantiate(bloodDamage, transform.position, Quaternion.identity);
    }

    //void OnCollisionEnter2D(Collision2D collision)
    //{
        //if(collision.gameObject.GetComponent<PigEnemy>())
        //{
            //Destroy(collision.gameObject);
        //}
    //}
}
