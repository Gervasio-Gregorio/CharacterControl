using UnityEngine;

public class StillEnemy : MonoBehaviour
{
    public GameObject bulletObject;
    public Transform player;
    public float shootingCoolDown = 0.6f;
    public float shoootingSpeed = 40f;
    public int health = 3;

    private float timer;

    void Start()
    {
        if (player == null)
            player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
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

        Destroy(bullet, 5f);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }
}