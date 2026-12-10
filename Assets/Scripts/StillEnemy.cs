using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class StillEnemy : MonoBehaviour
{
    public GameObject bulletObject;
    public Transform player;
    public float shootingCoolDown = 0.6f;
    public float shoootingSpeed = 40f;
    int health = 3;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if(timer >= shootingCoolDown)
        {
            ShootPlayer();
            timer = 0f;
        }
        

    }
        /*public void TakeDamage()
    {
        if (player == null) return;
        if (player != null)
        {
            health -= player.playerDmg;
        }
        
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }*/
    void ShootPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        GameObject bullet = Instantiate(bulletObject, transform.position, Quaternion.identity);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        rb.linearVelocity = direction * shoootingSpeed;
    }
}
