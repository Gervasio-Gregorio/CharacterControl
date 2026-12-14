using UnityEngine;

public class TankEnemy : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public int health = 5;
    public int damage = 3;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;

    private float attackTimer;

    void Start()
    {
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
        
        Vector3 target = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.LookAt(target);

        attackTimer += Time.deltaTime;
        if (Vector3.Distance(transform.position, target) <= attackRange && attackTimer >= attackCooldown)
        {
            player.GetComponent<CharacterMechanics>().TakeDamage(damage);
            attackTimer = 0f;
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }
}
