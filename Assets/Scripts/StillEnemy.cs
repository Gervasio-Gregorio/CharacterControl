using UnityEngine;

public class StillEnemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] Transform player;
    [SerializeField] int health = 3;

    [Header("Shooting")]
    [SerializeField] GameObject bulletObject;
    [SerializeField] float shootingRange = 25f;
    [SerializeField] float shootingCoolDown = 0.6f;
    [SerializeField] float shootingSpeed = 5f;
    [SerializeField] float timeToLive = 100f;

    [Header("Animator")]
    [SerializeField] Animator animator;
    [SerializeField] float attackAnimDuration = 0.4f;

    private float timer;
    private float attackAnimTimer;
    private bool isDead;
    private string currentState;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            CharacterMechanics plr = FindAnyObjectByType<CharacterMechanics>();
            if (plr != null)
            {
                player = plr.transform;
            }
        }

        ChangeAnimation("StillIdle");
    }

    void Update()
    {
        if (player == null) return;

        FacePlayer();

        if (isDead) return;

        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, target);

        if (distance > shootingRange)
        {
            timer = 0f;
            attackAnimTimer = 0f;
            ChangeAnimation("StillIdle");
            return;
        }

        if (attackAnimTimer > 0f)
        {
            attackAnimTimer -= Time.deltaTime;
            ChangeAnimation("StillAttack");
        }
        else
        {
            ChangeAnimation("StillIdle");
        }

        timer += Time.deltaTime;
        if (timer >= shootingCoolDown)
        {
            ShootPlayer();
            timer = 0f;
            attackAnimTimer = attackAnimDuration;
        }
    }

    private void FacePlayer()
    {
        Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        if ((lookTarget - transform.position).sqrMagnitude > 0.0001f)
        {
            transform.LookAt(lookTarget);
        }
    }

    void ShootPlayer()
    {
        currentState = null;
        ChangeAnimation("StillAttack");

        if (bulletObject == null)
        {
            Debug.LogWarning("Bullet Object is not assigned on StillEnemy.");
            return;
        }

        Vector3 direction = (player.position - transform.position).normalized;
        Vector3 spawnPos = transform.position + direction * 1.2f;

        GameObject bullet = Instantiate(bulletObject, spawnPos, Quaternion.LookRotation(direction));

        // ignore collisions with this enemy's own colliders
        Collider[] spawnCols = bullet.GetComponentsInChildren<Collider>();
        Collider[] enemyCols = GetComponentsInChildren<Collider>();
        foreach (Collider bCol in spawnCols)
        {
            foreach (Collider eCol in enemyCols)
            {
                if (bCol != null && eCol != null)
                {
                    Physics.IgnoreCollision(bCol, eCol, true);
                }
            }
        }

        // play StillProjectile on the bullet's Animator
        Animator bulletAnimator = bullet.GetComponentInChildren<Animator>();
        if (bulletAnimator != null && bulletAnimator.isActiveAndEnabled && bulletAnimator.runtimeAnimatorController != null)
        {
            int projHash = Animator.StringToHash("StillProjectile");
            if (bulletAnimator.HasState(0, projHash))
            {
                bulletAnimator.Play(projHash, 0, 0f);
            }
        }

        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb == null)
        {
            bulletRb = bullet.AddComponent<Rigidbody>();
        }
        bulletRb.useGravity = false;
        bulletRb.linearVelocity = direction * shootingSpeed;

        Destroy(bullet, timeToLive);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;
        if (health <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        if (isDead) return;
        isDead = true;

        Collider playerCol = player != null ? player.GetComponent<Collider>() : null;
        if (playerCol != null)
        {
            foreach (Collider col in GetComponentsInChildren<Collider>())
            {
                if (col != null)
                {
                    Physics.IgnoreCollision(col, playerCol, true);
                }
            }
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        ChangeAnimation("StillDeath");
    }

    private void ChangeAnimation(string newState)
    {
        if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) return;
        if (currentState == newState) return;

        int stateHash = Animator.StringToHash(newState);
        if (!animator.HasState(0, stateHash))
        {
            Debug.LogWarning("Missing animator state on layer 0: " + newState);
            return;
        }

        animator.Play(stateHash, 0, 0f);
        currentState = newState;
    }
}