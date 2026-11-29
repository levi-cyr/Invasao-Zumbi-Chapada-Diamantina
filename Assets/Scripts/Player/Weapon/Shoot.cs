using UnityEngine;

public class Shoot : MonoBehaviour
{
    [Header("Components")]
    public Transform aim;
    public GameObject bullet;
    PlayerController playerController;

    [Header("Shoot Settings")]
    public float fireForce = 10f;
    public float shootCooldown = 0.6f;
    float shootTimer = 0.5f;

    public int currentAmmo;
    public int maxAmmo = 30; // quantidade maxima de bala na arma

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
        shootTimer = shootCooldown;
        currentAmmo = maxAmmo; // inicia com a quantidade máxima de balas
    }

    void Update()
    {
        shootTimer += Time.deltaTime;

        if (Input.GetMouseButton(0) && !playerController.IsWalking && currentAmmo > 0) // só atira se eu apertar o botao esquerdo do mouse, o player estiver parado e a munição atual for maior que 0
        {
            OnShoot();
        }
    }

    void OnShoot()
    {
        if (shootTimer > shootCooldown)
        {
            currentAmmo--; // perde 1 munição
            shootTimer = 0;
            GameObject intBullet = Instantiate(bullet, aim.position, aim.rotation);
            intBullet.GetComponent<Rigidbody2D>().AddForce(-aim.up * fireForce, ForceMode2D.Impulse);
            Destroy(intBullet, 1f);
            GameManager.Instance?.PlayShotSound();
        }

    }
}
