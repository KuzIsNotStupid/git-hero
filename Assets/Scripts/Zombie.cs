using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Zombie : MonoBehaviour
{
    public float speed;
    public float normalSpeed;
    public Transform[] points;
    public int health;
    Animator animator;
    public int damage;
    private Player player;
    public GameObject coins;
    public GameObject bloodDamage;

    public enum TypeObject { zombie, target, zombiePixel}
    public TypeObject typeObject;

    public int i;
    bool onceDoing = false;

    SlowMotion slowMotion;
    public GameObject bloodZombie;
    public GameObject bloodPlayer;

    public GameObject attackSound;
    public GameObject zombieDeath;

    private float timeBtwAttack;
    public float startTimeBtwAttack;
    bool attack = false;

    void Start()
    {
        player = FindObjectOfType<Player>();
        animator = GetComponent<Animator>();
        slowMotion = FindObjectOfType<SlowMotion>();
    }

    void Update()
    {
        if (health <= 0)
        {
            if(!onceDoing)
            {
                Instantiate(coins, transform.position, Quaternion.identity);
                onceDoing = true;
            }
            if(typeObject == TypeObject.zombie)
            {
                speed = 0f;
                Instantiate(bloodZombie, transform.position, Quaternion.identity);
                Instantiate(zombieDeath, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }
            else if(typeObject == TypeObject.zombiePixel)
            {
                Instantiate(bloodZombie, transform.position, Quaternion.identity);
                Instantiate(zombieDeath, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }
            else if(typeObject == TypeObject.target)
            {
                Destroy(gameObject);
            }
            slowMotion.SlowEffect();
        }

        if(attack)
        {
            if(timeBtwAttack <= 0)
            {
                OnEnemyAttack();
                timeBtwAttack = startTimeBtwAttack;
            }
            else
            {
                timeBtwAttack -= Time.deltaTime;
            }
        }
    }

    void FixedUpdate()
    {
        if(typeObject == TypeObject.zombie | typeObject == TypeObject.zombiePixel)
        {
            transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.fixedDeltaTime);
            if (Vector2.Distance(transform.position, points[i].position) < 0.2f)
            {
                if (i > 0)
                {
                    i = 0;
                    transform.eulerAngles = new Vector3(0, 180, 0);
                }
                else
                {
                    i = 1;
                    transform.eulerAngles = new Vector3(0, 0, 0);
                }
            }
        }
    }

    public void DamageZombie(int damage)
    {
        health -= damage;
        Instantiate(bloodDamage, transform.position, Quaternion.identity);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.GetComponent<Player>())
        {
            if(typeObject == TypeObject.zombie)
            {
                animator.SetTrigger("attack");
            }
            
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>())
        {
            if (typeObject == TypeObject.zombiePixel)
            {
                attack = true;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Player>())
        {
            if (typeObject == TypeObject.zombiePixel)
            {
                attack = false;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<Player>())
        {
            speed = 0f;
            if(player.transform.position.x < transform.position.x)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
            }
        }

        if(collision.gameObject.GetComponent<Zombie>() || collision.gameObject.GetComponent<PigEnemy>())
        {
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Player>())
        {
            speed = normalSpeed;
            if (player.transform.position.x > transform.position.x)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
            }
        }
    }

    public void OnEnemyAttack()
    {
        player.health -= damage;
        Instantiate(bloodPlayer, player.transform.position, Quaternion.identity);
        Instantiate(attackSound, player.transform.position, Quaternion.identity);
    }
}
