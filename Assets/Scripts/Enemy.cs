using UnityEngine;

public class Enemy : MonoBehaviour
{
    // this takes the CharacterMechanics script as a reference
    private CharacterMechanics player;

    [Header("CamDetails")]
    [Tooltip("Cam")]

    public Camera enemyCam;

    [Header("Details")]
    private float health = 3f;
    
    

    private object enemy;

    public float enemyDmg = 2f;
    private float charDistance = 20f;

    private float stopDistance = 2f;

    private float enemySpeed = 2f;

    public Transform playerBody;
    public float attackCooldown = 2f;
    private float attackTimer = 0f;

    public GameObject bulletObject;
    public float shootingCoolDown = 4f;
    public float shoootingSpeed = 40f;

    private float timer;

    private void Awake()
    {
        // grabs the player object from the script
        player = FindAnyObjectByType<CharacterMechanics>();
    }

    void Update()
    {
        EnemyMovement();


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

        if (player == null || enemyCam == null) return;

        // this script makes the enemy ALWAYS look at the player no matter what like how it is in DOOM
        Vector3 lookTarget = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        transform.LookAt(lookTarget);

        // i added this be cause unity is a cunt and doesnt allow me to use the QUAD object to be set in a certain rotation
        transform.Rotate(0f, 180f, 0f);

        // shoots a raycast from enemy cam and sees if it sees player
        if (Physics.Raycast(enemyCam.transform.position, enemyCam.transform.forward, out RaycastHit hit, charDistance))
        {
            if (hit.collider.gameObject == player.gameObject)
            {
                //  moves towards the player till stopDistance condition is set
                float distance = Vector3.Distance(transform.position, player.transform.position);

                if (distance <= charDistance && distance > stopDistance)
                {
                    transform.position = Vector3.MoveTowards(transform.position, player.transform.position, enemySpeed * Time.deltaTime);
                }
                else
                {
                    attackTimer += Time.deltaTime;

                    if (attackTimer >= attackCooldown)
                    {
                        player.TakePlrDamage(enemyDmg);
                        attackTimer = 0f;

                    }

                    timer += Time.deltaTime;
                    if (timer >= shootingCoolDown)
                    {
                        ShootPlayer();
                        timer = 0f;
                    }
                }
            }
        }
    }
    void ShootPlayer()
    {
        Vector3 direction = (playerBody.position - transform.position).normalized;
        GameObject bullet = Instantiate(bulletObject, transform.position, Quaternion.identity);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        rb.linearVelocity = direction * shoootingSpeed;
        Destroy(bullet, 3f);
    }
}
