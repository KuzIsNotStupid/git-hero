using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Gun : MonoBehaviour
{
    public GameObject bullet;
    public Transform firePoint;
    public LayerMask enemy;
    public float startTimeBtwShoot;
    private float timeBtwShoot;

    public Text pistolText;

    public int pistolAmmunitionCount = 5;

    bool canShoot = false;
    Player player;
    public GameObject shootEffect;

    void Start()
    {
        player = FindObjectOfType<Player>();
    }

    void Update()
    {
        pistolText.text = pistolAmmunitionCount.ToString();
        //desktop
        if(timeBtwShoot <= 0)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                if (pistolAmmunitionCount > 0)
                {
                    canShoot = true;
                }
                else
                {
                    canShoot = false;
                }
            }
        }
        else
        {
            timeBtwShoot -= Time.deltaTime;
        }
        if(Input.GetKeyUp(KeyCode.Space))
        {
            canShoot = false;
        }

        //mobile
        if (canShoot == true)
        {
            if(timeBtwShoot <= 0)
            {
                if(pistolAmmunitionCount > 0)
                {
                    pistolAmmunitionCount -= 1;
                    Instantiate(bullet, firePoint.position, transform.rotation);
                    Instantiate(shootEffect, firePoint.position, transform.rotation);
                    timeBtwShoot = startTimeBtwShoot;
                }
                else
                {
                    ShootUp();
                }
            }
            else
            {
                timeBtwShoot -= Time.deltaTime;
            }
        }

        

        
    }

    //public void Shoot()
    //{
        //if(canShoot == true)
        //{
            //pistolAmmunitionCount -= 1;
            //Instantiate(bullet, firePoint.position, transform.rotation);
            //Instantiate(shootEffect, firePoint.position, transform.rotation);
            //timeBtwShoot = startTimeBtwShoot;
        //}
    //}

    public void ShootMobileDown()
    {
        canShoot = true;
    }
    public void ShootUp()
    {
        canShoot = false;
    }
}
