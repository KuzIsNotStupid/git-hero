using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class FinishManager : MonoBehaviour
{
    public CinemachineVirtualCamera virtualCamera;
    bool zoom = false;
    public int needCash;
    Player player;

    LevelManager levelManager;

    public enum Type { Simple, TimelineTrigger}
    public Type type;
    public PlayableDirector playableDirector;
    public GameObject winSound;

    public Cash cash;

    void Start()
    {
        player = FindObjectOfType<Player>();
        levelManager = FindObjectOfType<LevelManager>();
        cash = FindObjectOfType<Cash>();
    }

    void Update()
    {
        if (zoom == true)
        {
            virtualCamera.m_Lens.OrthographicSize -= 0.1f;
            Invoke("Zoom", 0.1f);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<Player>())
        {
            if(type == Type.Simple)
            {
                if (player.cash >= needCash)
                {
                    UnLockLevel();
                    Instantiate(winSound, transform.position, Quaternion.identity);
                    zoom = true;
                    other.GetComponent<Player>().speed = 0;
                    player.animator.SetTrigger("finish");
                    GameObject[] cars = GameObject.FindGameObjectsWithTag("car");

                    for (int i = 0; i < cars.Length; i++)
                    {
                        Destroy(cars[i].gameObject);
                    }
                    cash.spawnOfCars = false;
                    Invoke("Load", 9f);
                }
            }

            if(type == Type.TimelineTrigger)
            {
                if(player.cash >= needCash)
                {
                    UnLockLevel();
                    playableDirector.enabled = true;
                    GameObject[] cars = GameObject.FindGameObjectsWithTag("car");
                    
                    for(int i = 0; i < cars.Length; i++)
                    {
                        Destroy(cars[i].gameObject);
                    }
                    cash.spawnOfCars = false;
                }
            }
        }
    }

    void Zoom()
    {
        zoom = false;
    }

    void Load()
    {
        levelManager.FadeToLoad();
    }

    public void UnLockLevel()
    {
        int currentLevel = SceneManager.GetActiveScene().buildIndex;

        if (currentLevel >= PlayerPrefs.GetInt("levels"))
        {
            PlayerPrefs.SetInt("levels", currentLevel);
        }
    }
}
