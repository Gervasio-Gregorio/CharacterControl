using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    //private Enemy enemy;
    public int damage = 1;
    public int health = 25;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<CharacterMechanics>().TakeDamage(damage);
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
