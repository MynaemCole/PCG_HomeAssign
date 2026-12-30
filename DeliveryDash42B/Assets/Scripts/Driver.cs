using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Driver : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float steerSpeed = 120f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] TMP_Text boostText;
    [SerializeField] TMP_Text healthText;
    SpriteRenderer spriteRenderer;

    int health = 100;
    
 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        boostText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;
        

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }

        float moveAmount = move * moveSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed* Time.deltaTime;

        transform.Rotate(0, 0, steerAmount);
        transform.Translate(0, moveAmount, 0);
    }



 IEnumerator FlashRed()
    {
            for (int i = 0; i < 5; i++)
            {
                spriteRenderer.color = Color.red;
                yield return new WaitForSeconds(0.1f);
                spriteRenderer.color = Color.white;
                yield return new WaitForSeconds(0.1f);
            }
    }


    IEnumerator GameOverDelay()
    {
         yield return new WaitForSeconds(2);
        SceneManager.LoadScene("GameOver");
    }
    IEnumerator BoostDuration()
        {
            yield return new WaitForSeconds(5);
            moveSpeed = regularSpeed;
            boostText.gameObject.SetActive(false);
        }

    IEnumerator RespawnBoost(GameObject boost)
    {
    boost.SetActive(false);
    yield return new WaitForSeconds(7);
    boost.SetActive(true);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = regularSpeed;
        boostText.gameObject.SetActive(false);

        health -= 10;
        healthText.text = "Health: " + health;
        StartCoroutine(FlashRed());

        if (health == 0) {
           StartCoroutine(GameOverDelay());
        }

    }

   
    

     void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            if (moveSpeed != boostSpeed)
            {
                moveSpeed = boostSpeed;                
                boostText.gameObject.SetActive(true);
                // boost respawn
                StartCoroutine(RespawnBoost(collision.gameObject));
                // boost duration
                StopCoroutine("BoostDuration");
                StartCoroutine("BoostDuration");
                
            }
            
        }
    }



}
