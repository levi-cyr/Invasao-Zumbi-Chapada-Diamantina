using Unity.VisualScripting;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    public float damage = 1;
    bool hasHit = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return; // se o tiro ja acertou ele nem toca o restante do codigo, serve p evitar dar + de 1 hit com a mesma bala no inimigo

        Enemy enemy = collision.GetComponent<Enemy>();

        if (enemy != null)
        {
            hasHit = true;
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
