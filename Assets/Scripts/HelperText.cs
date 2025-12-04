using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelperText : MonoBehaviour
{
    public Animator helperAnimator;
    Player player;

    void Start()
    {
        player = FindObjectOfType<Player>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<Player>())
        {
            helperAnimator.SetBool("active", true);
            player.speed = 0f;
        }
    }

    public void CloseBox()
    {
        helperAnimator.SetBool("active", false);
        player.speed = player.normalSpeed;
        Destroy(gameObject);
    }
}
