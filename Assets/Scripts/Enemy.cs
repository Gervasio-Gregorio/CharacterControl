using UnityEngine;

public class Enemy : MonoBehaviour
{
    // this takes the CharacterMechanics script as a reference
    private CharacterMechanics player;

    [Header("Details")]
    private float health = 3f;

    private Camera enemyCam;

    private object enemy;
    private float charDistance = 5f;
    //private float enemySpeed = 2f;
    
    private void Awake()
    {
        enemyCam = GameObject.FindWithTag("EnemyCam").GetComponent<Camera>();
        // grabs the player object from the script
        player = FindAnyObjectByType<CharacterMechanics>();
    }

    void Update()
    {

    }

    public void TakeDamage()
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
    }

    private void EnemyMovement()
    {

        if (enemy == null || enemyCam == null) return;
        if (enemy != null && enemyCam != null)
        {
            if (Physics.Raycast(enemyCam.transform.position, enemyCam.transform.position, out RaycastHit hit, charDistance))
            {

            }
            
            if (Vector3.Distance(transform.position, player.transform.position) >= charDistance)
            {
                
            }
        }
    }
}
