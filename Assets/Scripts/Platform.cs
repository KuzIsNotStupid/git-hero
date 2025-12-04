using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    public float speed;
    private float waitTime;
    public float startWaitTime;

    public Transform[] movePoints;
    private int random;

    void Start()
    {
        waitTime = startWaitTime;
        random = Random.Range(0, movePoints.Length);
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, movePoints[random].position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, movePoints[random].position) < 0.2f)
        {
            if (waitTime <= 0)
            {
                random = Random.Range(0, movePoints.Length);
                waitTime = startWaitTime;
            }
            else
            {
                waitTime -= Time.deltaTime;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<Player>())
        {
            random = Random.Range(0, movePoints.Length);
            waitTime = startWaitTime;
        }
    }
}
