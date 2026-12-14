using UnityEngine;

public class StillEnemy : MonoBehaviour
{
    [SerializeField] GameObject bulletObject;
    [SerializeField] Transform player;
    [SerializeField] float shootingCoolDown = 0.6f;
    [SerializeField] float shoootingSpeed = 40f;
    [SerializeField] int health = 3;
    [SerializeField] float timeToLive;

    private float timer;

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
        timer += Time.deltaTime;
        if (timer >= shootingCoolDown)
        {
            ShootPlayer();
            timer = 0f;
        }
    }

    void ShootPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        Vector3 spawnPos = transform.position + direction * 1f;

        GameObject bullet = Instantiate(bulletObject, spawnPos, Quaternion.LookRotation(direction));
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = direction * shoootingSpeed;

        Destroy(bullet, timeToLive);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }
}