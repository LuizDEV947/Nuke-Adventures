using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    public enum BossState
    {
        Patrol,
        Stunned,
        Recover,
        Dead
    }

    [Header("Estado")]
    public BossState state = BossState.Patrol;

    [Header("Vida")]
    public int hp = 5;

    [Header("Movimento")]
    public float speed = 3f;
    public float amplitude = 0.3f;
    public float frequency = 2f;

    private bool goingRight = true;
    private float baseY;

    [Header("Ataque")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Transform player;

    [Tooltip("Tempo entre cada tiro")]
    public float attackInterval = 2f;

    private float attackTimer;

    [Header("Stun")]
    public float stunTime = 3f;

    private float stateTimer;

    [Header("Componentes")]
    private SpriteRenderer sr;
    private Rigidbody2D rb;


    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        baseY = transform.position.y;

        state = BossState.Patrol;

        stateTimer = 0f;
        attackTimer = 0f;

        goingRight = true;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        }

        if (sr != null)
        {
            sr.color = Color.white;
        }
    }


    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        if (state == BossState.Dead)
            return;

        switch (state)
        {
            case BossState.Patrol:
                Patrol();
                break;

            case BossState.Stunned:
                Stunned();
                break;

            case BossState.Recover:
                // Recover é controlado pela Coroutine
                break;
        }
    }


    // =========================================================
    // PATROL
    // =========================================================

    void Patrol()
    {
        // =====================================================
        // MOVIMENTO
        // =====================================================

        Move();


        // =====================================================
        // ATAQUE CONTÍNUO
        // =====================================================

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            Shoot();

            attackTimer = 0f;
        }
    }


    // =========================================================
    // MOVIMENTO
    // =========================================================

    void Move()
    {
        Vector3 position = transform.position;

        // -----------------------------------------------------
        // MOVIMENTO HORIZONTAL
        // -----------------------------------------------------

        if (goingRight)
        {
            position.x += speed * Time.deltaTime;
        }
        else
        {
            position.x -= speed * Time.deltaTime;
        }


        // -----------------------------------------------------
        // FLUTUAÇÃO
        // -----------------------------------------------------

        position.y =
            baseY +
            Mathf.Sin(Time.time * frequency) * amplitude;


        transform.position = position;
    }


    // =========================================================
    // DETECTAR PAREDE
    // =========================================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state != BossState.Patrol)
            return;

        if (collision.collider.CompareTag("Wall"))
        {
            goingRight = !goingRight;

            Flip();

            Debug.Log("BOSS BATEU NA PAREDE E VOLTOU!");
        }
    }


    // =========================================================
    // VIRAR SPRITE
    // =========================================================

    void Flip()
    {
        if (sr != null)
        {
            sr.flipX = !sr.flipX;
        }
    }


    // =========================================================
    // ATAQUE
    // =========================================================

    void Shoot()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning(
                "Projectile Prefab não foi configurado!"
            );

            return;
        }

        if (firePoint == null)
        {
            Debug.LogWarning(
                "Fire Point não foi configurado!"
            );

            return;
        }

        if (player == null)
        {
            Debug.LogWarning(
                "Player não foi configurado!"
            );

            return;
        }


        // Cria o projétil

        GameObject bullet = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );


        // Procura o script Projectile

        Projectile p =
            bullet.GetComponent<Projectile>();


        if (p != null)
        {
            Vector2 direction =
                (player.position - firePoint.position)
                .normalized;

            p.Initialize(direction);
        }
        else
        {
            Debug.LogWarning(
                "O Projectile Prefab não possui o script Projectile!"
            );
        }
    }


    // =========================================================
    // STUN
    // =========================================================

    public void Stun()
    {
        if (state == BossState.Dead)
            return;

        if (state == BossState.Stunned)
            return;


        Debug.Log("BOSS FICOU STUNNED!");


        // Muda estado

        state = BossState.Stunned;

        stateTimer = 0f;


        // Zera o timer do ataque

        attackTimer = 0f;


        // -----------------------------------------------------
        // FÍSICA
        // -----------------------------------------------------

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;

            rb.gravityScale = 3f;

            rb.linearVelocity = Vector2.zero;
        }


        // -----------------------------------------------------
        // COR AZUL
        // -----------------------------------------------------

        if (sr != null)
        {
            sr.color = Color.blue;
        }
    }


    // =========================================================
    // STUNNED
    // =========================================================

    void Stunned()
    {
        stateTimer += Time.deltaTime;


        // O Boss NÃO:
        //
        // - anda
        // - ataca
        // - flutua
        //
        // Ele fica parado/caindo pela física.


        if (stateTimer >= stunTime)
        {
            if (rb != null)
            {
                rb.gravityScale = 0f;

                rb.linearVelocity = Vector2.zero;

                rb.bodyType = RigidbodyType2D.Kinematic;
            }


            // Volta para a altura original

            transform.position = new Vector3(
                transform.position.x,
                baseY,
                transform.position.z
            );


            stateTimer = 0f;


            if (sr != null)
            {
                sr.color = Color.white;
            }


            state = BossState.Patrol;


            Debug.Log("BOSS SAIU DO STUN!");
        }
    }


    // =========================================================
    // DANO
    // =========================================================

    public void TakeDamage()
    {
        // Só pode tomar dano enquanto estiver azul

        if (state != BossState.Stunned)
        {
            Debug.Log(
                "BOSS NÃO ESTÁ STUNNED!"
            );

            return;
        }


        // Diminui vida

        hp--;


        Debug.Log(
            "HP DO BOSS: " + hp
        );


        // Morreu?

        if (hp <= 0)
        {
            Die();
            return;
        }


        // Continua vivo

        StartCoroutine(Recover());
    }


    // =========================================================
    // RECOVER
    // =========================================================

    IEnumerator Recover()
    {
        state = BossState.Recover;


        if (sr != null)
        {
            sr.color = Color.white;
        }


        // -----------------------------------------------------
        // AUMENTA VELOCIDADE
        // -----------------------------------------------------

        speed += 0.5f;


        // -----------------------------------------------------
        // PISCA
        // -----------------------------------------------------

        for (int i = 0; i < 8; i++)
        {
            if (sr != null)
            {
                sr.enabled = !sr.enabled;
            }

            yield return new WaitForSeconds(0.15f);
        }


        if (sr != null)
        {
            sr.enabled = true;
        }


        // -----------------------------------------------------
        // VOLTA PARA PATROL
        // -----------------------------------------------------

        stateTimer = 0f;

        attackTimer = 0f;

        state = BossState.Patrol;


        Debug.Log(
            "BOSS VOLTOU A ATACAR!"
        );
    }


    // =========================================================
    // MORTE
    // =========================================================

    void Die()
    {
        state = BossState.Dead;


        Debug.Log(
            "BOSS MORREU!"
        );


        Destroy(gameObject);
    }
}
