using UnityEngine;

public class FastEnemy : MonoBehaviour
{
    [Header("Stats")]
    public Transform player;
    public float speed = 8f;
    public int health = 1;
    public int damage = 3;

    [Header("Mechanics")]
    public float detectionRange = 25f;
    public float stopDistance = 2.5f;
    public float attackRange = 2.7f;
    public float attackCooldown = 0.5f;

    [Header("Animator")]
    public Animator animator;

    private float attackTimer;
    private bool isDead;
    private string currentState;
    private Rigidbody rb;

    void Start()
    {
        // ANIMATION DO NOT TOUCH!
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
    }

    void Update()
    {
        if (player == null) return;

        // always will face player
        FacePlayer();

        if (isDead) return;

        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, target);

        // will play idle animation and stop moving if player is far enough
        if (distance > detectionRange)
        {
            ChangeAnimation("FastIdle");
            return;
        }

        // if enemy is at a certain distance it will walk towards the player
        if (distance > stopDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            ChangeAnimation("FastWalk");
            attackTimer = 0f;
        }
        // if its close enough it will start attacking the player
        else
        {
            ChangeAnimation("FastAttack");

            attackTimer += Time.deltaTime;
            if (distance <= attackRange && attackTimer >= attackCooldown)
            {
                CharacterMechanics characterScript = player.GetComponent<CharacterMechanics>();
                if (characterScript != null)
                {
                    characterScript.TakeDamage(damage);
                }
                attackTimer = 0f;
            }
        }
    }

    private void FacePlayer()
    {
        // keep rotation locked to y axis so it doesnt tilt and always faces the player
        Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        if ((lookTarget - transform.position).sqrMagnitude > 0.0001f)
        {
            transform.LookAt(lookTarget);
        }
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
        isDead = true;

        Debug.Log("Enemy died: " + name);

        EnemySpawner spawner = GetComponentInParent<EnemySpawner>();
        if (spawner == null)
        {
            spawner = FindAnyObjectByType<EnemySpawner>();
        }
        if (spawner != null)
        {
            spawner.RegisterEnemyDeath(gameObject);
        }

        // ignore collision with player only so it stays on the floor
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

        // play death animation
        ChangeAnimation("FastDeath");
    }

    private void ChangeAnimation(string newState)
    {
        // avoids calling play if the state name does not exist
        if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) return;
        if (currentState == newState) return;

        int stateHash = Animator.StringToHash(newState);
        if (!animator.HasState(0, stateHash))
        {
            Debug.LogWarning("missing animator state on layer 0: " + newState);
            return;
        }

        animator.Play(stateHash, 0, 0f);
        currentState = newState;
    }
}