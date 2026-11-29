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

    [Header("Audio Clips")]
    public AudioClip healClip;
    public AudioClip collectAmmoClip;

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
            if (healthScript.currentHealth == healthScript.maxHealth) return;

            healthScript.currentHealth++;
            healEffect.SetActive(true);
            healthScript.UpdateHealthBar();
            Destroy(collision.gameObject);

            GameManager.Instance?.PlaySFX(healClip, 3f);
            StartCoroutine(TurnOffEffects());
        }

        if (collision.gameObject.CompareTag("Ammo"))
        {
            if (shootScript.currentAmmo == shootScript.maxAmmo) return; // se ta com munição cheia nada acontece, é só p n frustrar o player fazendo perder a munição, mas se ele pega tendo 14 ai fodase problema dele 

            shootScript.currentAmmo = 30;
            collectAmmoEffect.SetActive(true);
            Destroy(collision.gameObject);

            GameManager.Instance?.PlaySFX(collectAmmoClip, 0.2f);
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
