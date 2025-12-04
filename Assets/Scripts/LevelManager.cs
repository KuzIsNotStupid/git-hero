using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Runtime.InteropServices;
using YG;

public class LevelManager : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void SkipLV();

    private Animator animator;
    int sceneIndex;
    public GameObject clickSound;

    private int sceneToContinue;
    

    void Start()
    {
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
        animator = GetComponent<Animator>();
    }

    public void FadeToLoad()
    {
        animator.SetTrigger("fade");
    }

    public void OnFadeComplete()
    {
        SceneManager.LoadScene(sceneIndex + 1);
        Instantiate(clickSound, transform.position, Quaternion.identity);
    }

    public void MainMenu()
    {
        YandexGame.FullscreenShow();
        Instantiate(clickSound, transform.position, Quaternion.identity);
        Time.timeScale = 1.25f;
        SceneManager.LoadScene(0);
        
    }
    public void LevelInt(int levelIndex)
    {
        Instantiate(clickSound, transform.position, Quaternion.identity);
        SceneManager.LoadScene(levelIndex);
    }

    public void RewardIsSkip()
    {
        SkipLV();
    }
}
