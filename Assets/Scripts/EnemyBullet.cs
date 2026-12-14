using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    //private Enemy enemy;
    [SerializeField] int damage = 1;

    void OnTriggerEnter(Collider other)
    {
        CharacterMechanics plr = other.GetComponentInParent<CharacterMechanics>();
        if (plr != null)
        {
            plr.TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        CharacterMechanics plr = collision.collider.GetComponentInParent<CharacterMechanics>();
        if (plr != null)
        {
            plr.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
    /*private void Awake()
    {
        // references Enemy.cs
        enemy = FindAnyObjectByType<Enemy>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Enemy>() != null)
        {
            Debug.Log("NULL");
            return;
        }

        CharacterMechanics player = other.GetComponentInParent<CharacterMechanics>();
        if (player == null && enemy == null)
        {
            Debug.Log("PLAYER AND ENEMY NOT FOUND");
            return;
        }
        if (player != null && enemy != null)
        {
            Debug.Log("PLAYER AND ENEMY FOUND");
            player.TakePlrDamage(enemy.enemyDmg + 10);
            Debug.Log("PLAYER TOOK 12 DAMAGE!");
        }

        Destroy(gameObject);
    }
}*/
