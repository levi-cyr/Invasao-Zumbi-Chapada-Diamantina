using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    public GameObject playerObject;
    public GameObject winScreen;
    public TMP_Text scoreText;
    public GameManager gameManager;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Win") && gameManager.canWin)
        {
            winScreen.SetActive(true);
            gameManager.stopTime = true;
            scoreText.text = "Pontuacao Final: " + gameManager.killCount;
            playerObject.SetActive(false);
        }
    }
}
