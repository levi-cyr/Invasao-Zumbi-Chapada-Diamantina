using System;
using UnityEngine;
using UnityEngine.Rendering;

public class Enemy : MonoBehaviour
{
    public static event Action OnEnemyKilled;

    [Header("Enemy Settings")]
    public float health = 3f;
    public float speed = 0.4f; // velocidade do inimigo (zumbi)

    [Header("Enemy Components")]
    Rigidbody2D rb; // rigidbody do inimigo
    public Transform target; // alvo do inimigo
    Vector2 moveDirection;

    bool isDead = false;

    [Header("Animação")]
    public float stoppingDistance = 0.15f;
    Animator anim;
    Vector2 rawDirection;
    Vector2 snappedDirection;
    Vector2 lastMoveDirection = Vector2.down;
    bool isMoving = false;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        target = GameObject.Find("Player").transform; // caça o gameobject do player
    }

    void Update()
    {
        if (isDead || target == null)
        {
            isMoving = false;
            rawDirection = Vector2.zero;
            snappedDirection = Vector2.zero;
            Animate();
            return;
        }

        Vector2 toTarget = target.position - transform.position;
        float distance = toTarget.magnitude;

        if (distance > stoppingDistance)
        {
            isMoving = true;
            rawDirection = toTarget.normalized;

            int x = Mathf.RoundToInt(rawDirection.x);
            int y = Mathf.RoundToInt(rawDirection.y);
            snappedDirection = new Vector2(x, y);

            if (snappedDirection != Vector2.zero)
            {
                lastMoveDirection = snappedDirection.normalized;
            }
        }
        else
        {
            isMoving = false;
            rawDirection = Vector2.zero;
            snappedDirection = Vector2.zero;
        }

        Animate();
    }

    void FixedUpdate()
    {
        if (isDead || !isMoving)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = rawDirection * speed;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        if (health <= 0)
        {
            isDead = true;
            OnEnemyKilled?.Invoke();
            Destroy(gameObject); //mata o zombie
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            playerHealth?.TakeDamage(1);
        }
    }

    void Animate()
    {
        if (anim == null) return;

        anim.SetFloat("MoveX", snappedDirection.x);
        anim.SetFloat("MoveY", snappedDirection.y);
        anim.SetFloat("MoveMagnitude", isMoving ? 1f : 0f);
        anim.SetFloat("LastMoveX", lastMoveDirection.x);
        anim.SetFloat("LastMoveY", lastMoveDirection.y);
    }
}
