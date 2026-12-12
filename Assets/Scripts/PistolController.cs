using UnityEngine;
using UnityEngine.InputSystem;

public class PistolController : MonoBehaviour
{
    public Camera cam;
    public int damage = 1;
    public float range = 300f;
    public float fireRate = 0.7f;
    public LayerMask hitMask = -1;
    private float fireTimer;

    void Start()
    {
        fireTimer = fireRate;
    }

    void Update()
    {
        fireTimer += Time.deltaTime;

        if (Mouse.current.leftButton.isPressed && fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    void Shoot()
    {
    Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    RaycastHit hit;

    if (Physics.Raycast(ray, out hit, range, hitMask))
{
    StillEnemy stillEnemy = hit.collider.GetComponentInParent<StillEnemy>();
    if (stillEnemy != null)
    {
        stillEnemy.TakeDamage(damage);
        return;
    }

    TankEnemy tankEnemy = hit.collider.GetComponentInParent<TankEnemy>();
    if (tankEnemy != null)
    {
        tankEnemy.TakeDamage(damage);
        return;
    }

    FastEnemy fastEnemy = hit.collider.GetComponentInParent<FastEnemy>();
    if (fastEnemy != null)
    {
        fastEnemy.TakeDamage(damage);
        return;
    }
}
    }
}
    /*public int damage = 1;
    public float range = 300f;

    void Update()
    {
        Shoot();
    }

    private void Shoot()
    {

        if (Mouse.current == null) return;

        /* Physics.Raycast shoots an invisible line (a "ray") and checks if it touches any collider.
        transform.position -> START of the ray: the position of the object this script is on (the pistol).
        out RaycastHit hit -> creates the variable "hit", which Unity fills with info about what was hit only valid if Raycast returns true. */

        /*if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range))
            {
                Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage();
                }
            }
        }
    }
}
*/
