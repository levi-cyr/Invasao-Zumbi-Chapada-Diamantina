using UnityEngine;
using TMPro;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject playerObject;
    public GameObject winScreen;
    public GameObject healEffect;

    [Header("Text")]
    public TMP_Text scoreText;

    [Header("Scripts")]
    public GameManager gameManager;
    Health healthScript;

    private void Start()
    {
        healthScript = GetComponent<Health>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Win") && gameManager.canWin)
        {
            winScreen.SetActive(true);
            gameManager.stopTime = true;
            scoreText.text = "Pontuacao Final: " + gameManager.killCount;
            playerObject.SetActive(false);
        }

        if (collision.gameObject.CompareTag("Medkit"))
        {
            if (healthScript.currentHealth == healthScript.maxHealth) return; // se ta de vida cheia nada acontece feijoada

            healthScript.currentHealth++; // aumenta vida com medkit
            healEffect.SetActive(true);
            healthScript.UpdateHealthBar();
            Destroy(collision.gameObject); // destroi o medkit

            StartCoroutine(TurnOffEffects());
        }

        if (collision.gameObject.CompareTag("Bullet"))
        {

        }
    }

    IEnumerator TurnOffEffects()
    {
        yield return new WaitForSeconds(1f);
        healEffect.SetActive(false);
    }
}
