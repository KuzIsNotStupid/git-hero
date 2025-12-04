using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TimelineController : MonoBehaviour
{
    bool fix = false;
    public Animator playerAnim;
    public RuntimeAnimatorController playerController;
    public PlayableDirector director;
    Player player;

    void OnEnable()
    {
        playerController = playerAnim.runtimeAnimatorController;
        playerAnim.runtimeAnimatorController = null;
        player = FindObjectOfType<Player>();
    }

    void Update()
    {
        if (director.state != PlayState.Playing && !fix)
        {
            fix = true;
            playerAnim.runtimeAnimatorController = playerController;
        }
        else
        {
            player.speed = 0f;
        }

        if(fix)
        {
            player.speed = player.normalSpeed;
        }
    }
}
