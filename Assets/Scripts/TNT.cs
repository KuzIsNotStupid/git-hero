using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TNT : MonoBehaviour
{
    public float waitTime;
    public bool timerCanGo = false;
    public Transform boomPos;
    public LayerMask enemyMask;
    public LayerMask spider;
    public LayerMask pigEnemy;
    public LayerMask police;
    public float boomRange;
    public int damage;
    bool once = false;
    bool once2 = false;

    Animator animator;

    public GameObject exploreEffect;

    public GameObject beforeExplore;
    public GameObject exploreSound;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (timerCanGo)
        {
            waitTime -= Time.deltaTime;
            animator.SetTrigger("trigger");
            if(!once)
            {
                Instantiate(beforeExplore, transform.position, Quaternion.identity);
                once = true;
            }
        }

        if (waitTime <= 0)
        {
            timerCanGo = false;
            
            CameraShake.Instance.Shake(10f, .5f);
            if(!once2)
            {
                Instantiate(exploreSound, transform.position, Quaternion.identity);
                Instantiate(exploreEffect, transform.position, Quaternion.identity);
                once2 = true;
            }
            if (timerCanGo == false)
            {
                Collider2D[] zombies = Physics2D.OverlapCircleAll(boomPos.position, boomRange, enemyMask);
                for (int i = 0; i < zombies.Length; i++)
                {
                    zombies[i].GetComponent<Zombie>().health -= damage;
                }

                Collider2D[] spiders = Physics2D.OverlapCircleAll(boomPos.position, boomRange, spider);
                for (int i = 0; i < spiders.Length; i++)
                {
                    spiders[i].GetComponent<Spider>().health -= damage;
                }

                Collider2D[] pigEnemies = Physics2D.OverlapCircleAll(boomPos.position, boomRange, pigEnemy);
                for (int i = 0; i < pigEnemies.Length; i++)
                {
                    pigEnemies[i].GetComponent<PigEnemy>().health -= damage;
                }

                Collider2D[] policeMen = Physics2D.OverlapCircleAll(boomPos.position, boomRange, police);
                for (int i = 0; i < policeMen.Length; i++)
                {
                    policeMen[i].GetComponent<Car>().health -= damage;
                }
            }
            Destroy(gameObject);
        }
    }

    

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(boomPos.position, boomRange);
    }
}
