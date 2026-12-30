using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;


public class Collision : MonoBehaviour
{

    [SerializeField] AudioClip pickupSFX;
    [SerializeField] [Range(0,1)] float pickupVolume = 0.5f;
    [SerializeField] AudioClip deliverySFX;
    [SerializeField] [Range(0,1)] float deliveryVolume = 0.5f;
    [SerializeField] TMP_Text scoreText;
    int Score = 0;
    bool win = false;
    bool hasPackage = false;

    [SerializeField] float destroyDelay = 0.5f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Pickup") && hasPackage == false)
        {
            Debug.Log("Package Collected");
            AudioSource.PlayClipAtPoint(pickupSFX, Camera.main.transform.position, pickupVolume);
            hasPackage = true;  
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, destroyDelay);            
        }

        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Package Delivered");
            AudioSource.PlayClipAtPoint(deliverySFX, Camera.main.transform.position, deliveryVolume);
            Score += 10;
            scoreText.text = "Score: " + Score;
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();  


            if (Score == 100) {
                if (!win) {
                    win = true;
                    StartCoroutine(WinScene());
                }
            }  
        }

        
    }
    IEnumerator WinScene() {
            yield return new WaitForSeconds(2); 
            SceneManager.LoadScene("WinScene");
        }
        
}
