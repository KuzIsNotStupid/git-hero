using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.InteropServices;
using YG;
using Cinemachine;


public class Player : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void GivingHearts();

    [DllImport("__Internal")]
    private static extern void Recovering();

    [SerializeField] CinemachineVirtualCamera virtualCamera;
    CinemachineComponentBase componentBase;
    [SerializeField] float sensitivity = 10f;

    public Joystick joystick;
    
    public float health;
    public float speed;
    public float jumpForce;
    float moveInput;

    public Rigidbody2D rb;

    private bool facingRight = true;
    private bool isGrounded;
    public Transform groundCheck;
    public float checkRadius;
    public LayerMask whatIsGround;

    public Animator animator;
    public float normalSpeed;
    public ControlType controlType;
    public enum ControlType { PC, Android}
    
    public GameObject androidObjects;
    public GameObject pausePanel;

    public int cash;
    public int coin;
    public Text cashText;
    public Text coinText;
    public Text healthText;

    public GameObject restartPanel;
    public GameObject playerObject;
    public GameObject bloodEffect;
    public GameObject coinSound;
    public GameObject checkSound;
    public GameObject gameOverSound;
    public GameObject jumpSound;
    public GameObject respawnSound;
    public GameObject littleMoney;

    public Gun gun;
    Cash cashComponent;

    public GameObject clickSound;
    public GameObject buySound;

    bool onceDoing = false;
    bool healthNull = false;

    void Start()
    {
        Time.timeScale = 1.25f;
        animator = GetComponent<Animator>();
        cashComponent = FindObjectOfType<Cash>();
        if(PlayerPrefs.HasKey("currentCoin"))
        {
            coin = PlayerPrefs.GetInt("currentCoin");
        }
        if(PlayerPrefs.HasKey("health"))
        {
            health = PlayerPrefs.GetFloat("health");
        }
        
    }

    void FixedUpdate()
    {
        if(controlType == ControlType.PC)
        {
            moveInput = Input.GetAxis("Horizontal");
        }
        else if(controlType == ControlType.Android)
        {
            androidObjects.SetActive(true);
            moveInput = joystick.Horizontal;
        }
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);

        if (facingRight == false && moveInput > 0)
        {
            Flip();
        }
        else if (facingRight == true && moveInput < 0)
        {
            Flip();
        }
        if(moveInput == 0)
        {
            animator.SetBool("run", false);
        }
        else
        {
            animator.SetBool("run", true);
        }
    }

    void Update()
    {
        healthText.text = health.ToString();
        cashText.text = cash.ToString();
        coinText.text = coin.ToString();
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);

        if (isGrounded == true && Input.GetKeyDown(KeyCode.W))
        {
            if(controlType == ControlType.PC)
            {
                DoJump();
            }
        }

        if(YandexGame.EnvironmentData.isMobile == true)
        {
            Android();
        }
        else if(YandexGame.EnvironmentData.isDesktop == true)
        {
            PC();
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(controlType == ControlType.PC)
            {
                pausePanel.SetActive(true);
                Instantiate(clickSound, transform.position, Quaternion.identity);
                Time.timeScale = 0f;
            }
        }
        
        if (health <= 0)
        {
            healthNull = true;
            animator.SetBool("isDead", true);
            restartPanel.SetActive(true);
            speed = 0f;
            GameObject[] cars = GameObject.FindGameObjectsWithTag("car");
            for (int i = 0; i < cars.Length; i++)
            {
                Destroy(cars[i].gameObject);
            }
            Time.timeScale = 0.001f;
        }

        if (healthNull == true)
        {
            health = 0f;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        transform.Rotate(0f, 180f, 0f);
    }

    public void DoJump()
    {
        if(isGrounded == true)
        {
            rb.velocity = Vector2.up * jumpForce;
            Instantiate(jumpSound, transform.position, Quaternion.identity);
        }
    }

    public void Android()
    {
        controlType = ControlType.Android;
    }

    public void PC()
    {
        controlType = ControlType.PC;
        androidObjects.SetActive(false);
    }

    public void DamagePlayer(int damage)
    {
        health -= damage;
        Instantiate(bloodEffect, transform.position, Quaternion.identity);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("platform"))
        {
            this.transform.parent = collision.transform;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("platform"))
        {
            this.transform.parent = null;
        }
    }

    public void BuyHearts()
    {
        if(coin < 100)
        {
            Debug.Log("мало денег");
            Instantiate(littleMoney, transform.position, Quaternion.identity);
        }
        else
        {
            Instantiate(buySound, transform.position, Quaternion.identity);
            health += 10;
            PlayerPrefs.SetFloat("health", health);
            PlayerPrefs.Save();
            coin -= 100;
            PlayerPrefs.SetInt("currentCoin", coin);
            PlayerPrefs.Save();
        }
    }

    public void Reset()
    {
        health = 50;
        coin = 0;
        PlayerPrefs.DeleteKey("health");
        PlayerPrefs.DeleteKey("currentCoin");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("spike"))
        {
            health -= 400;
            Instantiate(bloodEffect, transform.position, Quaternion.identity);
        }
        else if(other.CompareTag("coin"))
        {
            Destroy(other.gameObject);
            coin++;
            PlayerPrefs.SetInt("currentCoin", coin);
            Instantiate(coinSound, transform.position, Quaternion.identity);
        }
        else if(other.CompareTag("checkPoint"))
        {
            PlayerPrefs.SetFloat("xPosition", transform.position.x);
            PlayerPrefs.SetFloat("yPosition", transform.position.y);
            Instantiate(checkSound, transform.position, Quaternion.identity);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1.25f;
        AudioListener.volume = 1f;
        PlayerPrefs.DeleteKey("xPosition");
        PlayerPrefs.DeleteKey("yPosition");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void HealthRecover()
    {
        Recovering();
    }

    public void PauseOn()
    {
        pausePanel.SetActive(true);
        Instantiate(clickSound, transform.position, Quaternion.identity);
        Time.timeScale = 0f;
    }

    public void PauseOff()
    {
        pausePanel.SetActive(false);
        Instantiate(clickSound, transform.position, Quaternion.identity);
        Time.timeScale = 1.25f;
    }

    public void PauseOnAds()
    {
        AudioListener.volume = 0f;
        Time.timeScale = 0f;
    }

    public void ContinueOnAds()
    {
        Time.timeScale = 1.25f;
        AudioListener.volume = 1f;
    }

    public void GiveHearts()
    {
        Instantiate(buySound, transform.position, Quaternion.identity);
        health += 50;
        PlayerPrefs.SetFloat("health", health);
        PlayerPrefs.Save();
    }

    public void RewardIsRecovering()
    {
        Time.timeScale = 1.25f;
        AudioListener.volume = 1f;
        healthNull = false;
        transform.position = new Vector2(PlayerPrefs.GetFloat("xPosition"), PlayerPrefs.GetFloat("yPosition"));
        restartPanel.SetActive(false);
        health = 500;
        speed = normalSpeed;
        Instantiate(respawnSound, transform.position, Quaternion.identity);
        animator.SetBool("isDead", false);
    }

    public void RewardIsHearts()
    {
        GivingHearts();
    }

    public void AudioShutdown()
    {
        AudioListener.volume = 0f;
    }
}
