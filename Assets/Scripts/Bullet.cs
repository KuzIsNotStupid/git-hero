using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public float timeOfDestroy;
    
    public float distance;
    public LayerMask whatIsSolid;
    public int damage;
    Player player;

    public GameObject[] shootSound;

    void Start()
    {
        Destroy(gameObject, timeOfDestroy);
        player = FindObjectOfType<Player>();
        int rand = Random.Range(0, shootSound.Length);
        Instantiate(shootSound[rand], transform.position, Quaternion.identity);
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        RaycastHit2D hitInfo = Physics2D.Raycast(transform.position, transform.up, distance, whatIsSolid);
        if (hitInfo.collider != null)
        {
            if (hitInfo.collider.GetComponent<Zombie>())
            {
                hitInfo.collider.GetComponent<Zombie>().DamageZombie(damage);
                CameraShake.Instance.Shake(5f, .3f);
                
                Destroy(gameObject);
            }
            else if(hitInfo.collider.GetComponent<Car>())
            {
                hitInfo.collider.GetComponent<Car>().DamageCar(damage);
                CameraShake.Instance.Shake(5f, .3f);
                Destroy(gameObject);
            }
            else if(hitInfo.collider.GetComponent<Player>())
            {
                hitInfo.collider.GetComponent<Player>().DamagePlayer(damage);
            }
            else if(hitInfo.collider.GetComponent<TNT>())
            {
                hitInfo.collider.GetComponent<TNT>().timerCanGo = true;
            }
            else if(hitInfo.collider.GetComponent<Spider>())
            {
                CameraShake.Instance.Shake(5f, .3f);
                hitInfo.collider.GetComponent<Spider>().health -= damage;
            }
            else if(hitInfo.collider.GetComponent<PigEnemy>())
            {
                CameraShake.Instance.Shake(5f, .3f);
                hitInfo.collider.GetComponent<PigEnemy>().DamageZombie(damage);
            }

            Destroy(gameObject);
        }
    }
}
