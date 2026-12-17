using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private int damage = 5;

    private void OnTriggerEnter(Collider other)
    {
        DamagePlayer(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        DamagePlayer(collision.collider);
    }

    private void DamagePlayer(Collider hitCollider)
    {
        if (hitCollider == null) return;

        CharacterMechanics plr = hitCollider.GetComponentInParent<CharacterMechanics>();
        if (plr != null)
        {
            plr.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }


        Destroy(gameObject);
    }
}