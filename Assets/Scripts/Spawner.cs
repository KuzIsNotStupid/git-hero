using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private float timeOfSpawn;
    public float startTimeOfSpawn;
    Cash cash;
    public GameObject car;

    void Start()
    {
        cash = FindObjectOfType<Cash>();
    }
    void Update()
    {
        if(timeOfSpawn <= 0)
        {
            if(cash.spawnOfCars == true)
            {
                Instantiate(car, transform.position, Quaternion.identity);
                timeOfSpawn = startTimeOfSpawn;
            }
        }
        else
        {
            timeOfSpawn -= Time.deltaTime;
        }
    }
}
