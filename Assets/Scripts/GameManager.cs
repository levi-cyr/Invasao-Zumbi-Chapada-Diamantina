using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public TMP_Text timer;
    public TMP_Text currentAmmoText;
    float timeLeft = 120f;
    public bool stopTime;

    [Header("Win condition")]
    public bool canWin = false;
    public int killCount = 0;
    public TMP_Text killCountText;

    [Header("Lose condition")]
    public GameObject loseScreen;
    public GameObject playerObject;

    public Shoot shootScript;

    [Header("Audio do tiro")]
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioClip[] shotClips;
    [SerializeField] Vector2 pitchRange = new(0.95f, 1.05f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        Enemy.OnEnemyKilled += AddKill;
    }

    private void OnDisable()
    {
        Enemy.OnEnemyKilled -= AddKill;
    }

    void Start()
    {
        stopTime = false;
        UpdateKillUI();
    }

    void Update()
    {
        Timer();
        CurrentAmmo();
    }

    void Timer()
    {
        if (!stopTime)
        {
            timeLeft -= Time.deltaTime;
            timer.text = "Time left: " + timeLeft.ToString("F0");
        }

        if (timeLeft <= 0)
        {
            stopTime = true;
            timeLeft = 0;
            timer.text = "Time Left: 0";
            loseScreen.SetActive(true);
            playerObject.SetActive(false);
        }
    }

    void CurrentAmmo()
    {
        currentAmmoText.text = "Current Ammo: " + shootScript.currentAmmo;
    }

    void AddKill()
    {
        killCount++;
        UpdateKillUI();

        if (killCount >= 30) // só ganha depois de matar 30 inimigos
        {
            canWin = true;
        }
    }

    void UpdateKillUI()
    {
        if (killCountText != null)
        {
            killCountText.text = "Kill Count: " + killCount;
        }
    }

    public void PlayShotSound()
    {
        if (sfxSource == null || shotClips == null || shotClips.Length == 0) return;

        AudioClip clip = shotClips[Random.Range(0, shotClips.Length)];
        sfxSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        sfxSource.PlayOneShot(clip);
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource == null || clip == null) return;

        sfxSource.pitch = 1f; // reseta o pitch caso o tiro tenha alterado antes
        sfxSource.PlayOneShot(clip, volumeScale);
    }
}
