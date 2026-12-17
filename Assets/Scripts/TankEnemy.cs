using UnityEngine;

public class TankEnemy : MonoBehaviour
{
    [Header("Stats")]
    public Transform player;
    public float speed = 2f;
    public int health = 4;
    public int damage = 4;

    [Header("Mechanics")]
    public float detectionRange = 20f;
    public float stopDistance = 1.5f;
    public float attackCooldown = 1f;

    [Header("Animator")]
    public Animator animator;

    private float attackTimer;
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
            if (plr != null) player = plr.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // always face the player
        FacePlayer();

        if (isDead) return;

        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, target);

        // if enemy is far away from the player, it will idle
        if (distance > detectionRange)
        {
            ChangeAnimation("TankIdle");
            return;
        }

        // if enemy sees the player in a certain distance it will walk to the player
        if (distance > stopDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            ChangeAnimation("TankWalk");
            attackTimer = 0f;
        }
        // if it reached the player it will attack the player via previous stopDistance condition
        else
        {
            ChangeAnimation("TankAttack");

            attackTimer += Time.deltaTime;
            if (attackTimer >= attackCooldown)
            {
                CharacterMechanics characterScript = player.GetComponent<CharacterMechanics>();
                if (characterScript != null) characterScript.TakeDamage(damage);
                attackTimer = 0f;
            }
        }
    }

    private void FacePlayer()
    {
        // will always look at the player in the y axis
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

        // ignore collision with player when it dies
        Collider playerCol = player != null ? player.GetComponent<Collider>() : null;
        if (playerCol != null)
        {
            foreach (Collider col in GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(col, playerCol, true);
            }
        }

        // disables the rigidbody physics
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // play death animation when it finally dies
        ChangeAnimation("TankDeath");
    }

    private void ChangeAnimation(string newState)
    {
        // conditions for animator state change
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