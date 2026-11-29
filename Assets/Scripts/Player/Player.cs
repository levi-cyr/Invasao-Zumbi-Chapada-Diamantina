using UnityEngine;
using TMPro;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject playerObject;
    public GameObject winScreen;
    public GameObject healEffect;
    public GameObject collectAmmoEffect;

    [Header("Text")]
    public TMP_Text scoreText;

    [Header("Scripts")]
    public GameManager gameManager;
    Health healthScript;
    Shoot shootScript;

    private void Start()
    {
        healthScript = GetComponent<Health>();
        shootScript = GetComponent<Shoot>();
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

        if (collision.gameObject.CompareTag("Ammo"))
        {
            if (shootScript.currentAmmo == shootScript.maxAmmo) return; // se ta com munição cheia nada acontece, é só p n frustrar o player fazendo perder a munição, mas se ele pega tendo 14 ai fodase problema dele 

            shootScript.currentAmmo = shootScript.currentAmmo + 15;
            collectAmmoEffect.SetActive(true);
            Destroy(collision.gameObject);

            StartCoroutine(TurnOffEffects());
        }
    }

    IEnumerator TurnOffEffects()
    {
        yield return new WaitForSeconds(1f);
        healEffect.SetActive(false);
        collectAmmoEffect.SetActive(false);
    }
}
